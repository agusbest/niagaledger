using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NiagaLedger.Api.Common;
using NiagaLedger.Api.Data;
using NiagaLedger.Api.Domain;
using NiagaLedger.Api.DTOs;
using NiagaLedger.Api.Models;

namespace NiagaLedger.Api.Services;

/// <summary>Sales and purchases. Each one updates stock and posts its journal together.</summary>
public class InvoiceService(AppDbContext db, LedgerService ledger, IConfiguration configuration)
{
    private static readonly Expression<Func<Invoice, InvoiceListItem>> ToListItem = i =>
        new InvoiceListItem(
            i.Id, i.Type, i.Number, i.Date, i.DueDate, i.Partner.Name,
            i.Total, i.PaidAmount, i.Total - i.PaidAmount,
            i.PaidAmount == 0 ? InvoiceStatus.Unpaid
                : i.PaidAmount < i.Total ? InvoiceStatus.PartiallyPaid
                : InvoiceStatus.Paid);

    public async Task<PagedResult<InvoiceListItem>> GetAsync(
        InvoiceType type, bool openOnly, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Invoices.AsNoTracking().Where(i => i.Type == type);

        if (openOnly)
            query = query.Where(i => i.PaidAmount < i.Total);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(i => i.Date).ThenByDescending(i => i.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(ToListItem)
            .ToListAsync(ct);

        return new PagedResult<InvoiceListItem>(items, page, pageSize, total);
    }

    public async Task<InvoiceResponse> GetByIdAsync(int id, CancellationToken ct) =>
        await db.Invoices
            .AsNoTracking()
            .Where(i => i.Id == id)
            .Select(i => new InvoiceResponse(
                i.Id, i.Type, i.Number, i.Date, i.DueDate, i.Partner.Name,
                i.Subtotal, i.VatRatePercent, i.VatAmount, i.Total,
                i.PaidAmount, i.Total - i.PaidAmount,
                i.PaidAmount == 0 ? InvoiceStatus.Unpaid
                    : i.PaidAmount < i.Total ? InvoiceStatus.PartiallyPaid
                    : InvoiceStatus.Paid,
                i.JournalEntryId, i.JournalEntry.Number,
                i.Lines.OrderBy(l => l.Id)
                    .Select(l => new InvoiceLineResponse(
                        l.Product.Code, l.Product.Name, l.Quantity, l.UnitPrice, l.Amount))
                    .ToList(),
                i.Payments.OrderBy(p => p.Id)
                    .Select(p => new PaymentResponse(
                        p.Date, p.Amount, p.CashAccount.Name, p.JournalEntryId, p.JournalEntry.Number))
                    .ToList()))
            .FirstOrDefaultAsync(ct)
        ?? throw new NotFoundException("Faktur tidak ditemukan.");

    public async Task<InvoiceResponse> CreateAsync(
        CreateInvoiceRequest request, int userId, CancellationToken ct)
    {
        var id = await ledger.InPostingTransactionAsync(
            () => PostInvoiceAsync(request, userId, ct), ct);

        return await GetByIdAsync(id, ct);
    }

    public async Task<InvoiceResponse> PayAsync(
        int invoiceId, CreatePaymentRequest request, int userId, CancellationToken ct)
    {
        var id = await ledger.InPostingTransactionAsync(
            () => PostPaymentAsync(invoiceId, request, userId, ct), ct);

        return await GetByIdAsync(id, ct);
    }

    private async Task<int> PostInvoiceAsync(
        CreateInvoiceRequest request, int userId, CancellationToken ct)
    {
        var requestId = request.RequestId!.Value;

        if (await db.JournalEntries.AnyAsync(j => j.RequestId == requestId, ct))
            return await db.Invoices
                .Where(i => i.JournalEntry.RequestId == requestId && i.Type == request.Type)
                .Select(i => (int?)i.Id)
                .FirstOrDefaultAsync(ct)
                ?? throw new ConflictException("RequestId sudah dipakai transaksi lain.");

        var isSale = request.Type == InvoiceType.Sales;
        var date = request.Date!.Value;
        var partnerType = isSale ? PartnerType.Customer : PartnerType.Supplier;

        if (request.DueDate < date)
            throw new BusinessRuleException("Jatuh tempo tidak boleh sebelum tanggal faktur.");

        var partner = await db.Partners
            .FirstOrDefaultAsync(p => p.Id == request.PartnerId && p.Type == partnerType, ct)
            ?? throw new NotFoundException(
                isSale ? "Pelanggan tidak ditemukan." : "Pemasok tidak ditemukan.");

        var invoice = new Invoice
        {
            Type = request.Type,
            Number = await ledger.NextNumberAsync(isSale ? "SI" : "PI", date, ct),
            Date = date,
            DueDate = request.DueDate!.Value,
            PartnerId = partner.Id,
            VatRatePercent = request.WithVat
                ? configuration.GetValue<decimal>("Accounting:VatRatePercent")
                : 0
        };

        var costOfGoodsSold = 0m;

        foreach (var line in request.Lines)
        {
            var product = await db.Products.FindAsync([line.ProductId], ct)
                ?? throw new NotFoundException("Barang tidak ditemukan.");

            var unitPrice = Money.Round(line.UnitPrice);
            var amount = line.Quantity * unitPrice;

            invoice.Lines.Add(new InvoiceLine
            {
                ProductId = product.Id,
                Quantity = line.Quantity,
                UnitPrice = unitPrice,
                Amount = amount
            });
            invoice.Subtotal += amount;

            if (isSale)
                costOfGoodsSold += await IssueStockAsync(invoice, product, line.Quantity, ct);
            else
                await MoveStockAsync(invoice, product, line.Quantity, amount, ct);
        }

        invoice.VatAmount = Money.Round(invoice.Subtotal * invoice.VatRatePercent / 100);
        invoice.Total = invoice.Subtotal + invoice.VatAmount;

        invoice.JournalEntry = await ledger.PostAsync(
            date,
            $"{(isSale ? "Penjualan" : "Pembelian")} {invoice.Number} - {partner.Name}",
            isSale ? JournalSource.Sales : JournalSource.Purchase,
            isSale
                ? await SalesLinesAsync(invoice, costOfGoodsSold, ct)
                : await PurchaseLinesAsync(invoice, ct),
            requestId,
            userId,
            ct);

        db.Invoices.Add(invoice);
        await db.SaveChangesAsync(ct);
        return invoice.Id;
    }

    private async Task<List<PostingLine>> SalesLinesAsync(
        Invoice invoice, decimal costOfGoodsSold, CancellationToken ct)
    {
        var lines = new List<PostingLine>
        {
            new(await ledger.AccountIdAsync(AccountCodes.Receivable, ct), invoice.Total, 0),
            new(await ledger.AccountIdAsync(AccountCodes.Sales, ct), 0, invoice.Subtotal)
        };

        if (invoice.VatAmount > 0)
            lines.Add(new(await ledger.AccountIdAsync(AccountCodes.VatOut, ct), 0, invoice.VatAmount));

        if (costOfGoodsSold > 0)
        {
            lines.Add(new(await ledger.AccountIdAsync(AccountCodes.CostOfGoodsSold, ct), costOfGoodsSold, 0));
            lines.Add(new(await ledger.AccountIdAsync(AccountCodes.Inventory, ct), 0, costOfGoodsSold));
        }

        return lines;
    }

    private async Task<List<PostingLine>> PurchaseLinesAsync(Invoice invoice, CancellationToken ct)
    {
        var lines = new List<PostingLine>
        {
            new(await ledger.AccountIdAsync(AccountCodes.Inventory, ct), invoice.Subtotal, 0)
        };

        if (invoice.VatAmount > 0)
            lines.Add(new(await ledger.AccountIdAsync(AccountCodes.VatIn, ct), invoice.VatAmount, 0));

        lines.Add(new(await ledger.AccountIdAsync(AccountCodes.Payable, ct), 0, invoice.Total));
        return lines;
    }

    private async Task<decimal> IssueStockAsync(
        Invoice invoice, Product product, int quantity, CancellationToken ct)
    {
        if (quantity > product.StockQuantity)
            throw new BusinessRuleException(
                $"Stok {product.Name} tidak cukup. Tersedia {product.StockQuantity}, diminta {quantity}.");

        var cost = StockValuation.CostOfIssue(quantity, product.StockQuantity, product.StockValue);
        await MoveStockAsync(invoice, product, -quantity, -cost, ct);
        return cost;
    }

    private async Task MoveStockAsync(
        Invoice invoice, Product product, int quantity, decimal value, CancellationToken ct)
    {
        // An earlier date would change the average cost of sales that are already posted
        var lastDate = await db.StockMovements
            .Where(m => m.ProductId == product.Id)
            .MaxAsync(m => (DateOnly?)m.Date, ct);

        if (lastDate > invoice.Date)
            throw new BusinessRuleException(
                $"{product.Name} sudah punya mutasi stok tanggal {lastDate:dd/MM/yyyy}. Gunakan tanggal itu atau sesudahnya.");

        product.StockQuantity += quantity;
        product.StockValue += value;

        db.StockMovements.Add(new StockMovement
        {
            ProductId = product.Id,
            Invoice = invoice,
            Date = invoice.Date,
            Quantity = quantity,
            Value = value,
            BalanceQuantity = product.StockQuantity,
            BalanceValue = product.StockValue
        });
    }

    private async Task<int> PostPaymentAsync(
        int invoiceId, CreatePaymentRequest request, int userId, CancellationToken ct)
    {
        var requestId = request.RequestId!.Value;

        if (await db.JournalEntries.AnyAsync(j => j.RequestId == requestId, ct))
            return await db.Payments
                .Where(p => p.JournalEntry.RequestId == requestId && p.InvoiceId == invoiceId)
                .Select(p => (int?)p.InvoiceId)
                .FirstOrDefaultAsync(ct)
                ?? throw new ConflictException("RequestId sudah dipakai transaksi lain.");

        var invoice = await db.Invoices
            .Include(i => i.Partner)
            .FirstOrDefaultAsync(i => i.Id == invoiceId, ct)
            ?? throw new NotFoundException("Faktur tidak ditemukan.");

        var date = request.Date!.Value;
        var amount = Money.Round(request.Amount);
        var outstanding = invoice.Total - invoice.PaidAmount;

        if (date < invoice.Date)
            throw new BusinessRuleException("Tanggal pembayaran tidak boleh sebelum tanggal faktur.");

        if (amount > outstanding)
            throw new BusinessRuleException(
                $"Pembayaran melebihi sisa tagihan (Rp {Money.Text(outstanding)}).");

        if (!await db.Accounts.AnyAsync(a => a.Id == request.CashAccountId && a.IsCash, ct))
            throw new BusinessRuleException("Pilih akun kas atau bank.");

        var isSale = invoice.Type == InvoiceType.Sales;
        var counterAccount = await ledger.AccountIdAsync(
            isSale ? AccountCodes.Receivable : AccountCodes.Payable, ct);

        var entry = await ledger.PostAsync(
            date,
            $"{(isSale ? "Terima dari" : "Bayar ke")} {invoice.Partner.Name} untuk {invoice.Number}",
            isSale ? JournalSource.Receipt : JournalSource.Disbursement,
            isSale
                ? [new(request.CashAccountId, amount, 0), new(counterAccount, 0, amount)]
                : [new(counterAccount, amount, 0), new(request.CashAccountId, 0, amount)],
            requestId,
            userId,
            ct);

        invoice.PaidAmount += amount;
        db.Payments.Add(new Payment
        {
            InvoiceId = invoice.Id,
            Date = date,
            Amount = amount,
            CashAccountId = request.CashAccountId,
            JournalEntry = entry
        });

        await db.SaveChangesAsync(ct);
        return invoice.Id;
    }
}
