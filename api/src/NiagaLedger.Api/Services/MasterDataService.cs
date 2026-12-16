using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NiagaLedger.Api.Common;
using NiagaLedger.Api.Data;
using NiagaLedger.Api.DTOs;
using NiagaLedger.Api.Models;

namespace NiagaLedger.Api.Services;

public class MasterDataService(AppDbContext db)
{
    private static readonly Expression<Func<Account, AccountResponse>> ToAccount = a =>
        new AccountResponse(a.Id, a.Code, a.Name, a.Type, a.IsCash, a.IsControl, a.IsActive);

    private static readonly Expression<Func<Product, ProductResponse>> ToProduct = p =>
        new ProductResponse(
            p.Id, p.Code, p.Name, p.SellingPrice, p.StockQuantity, p.StockValue,
            p.StockQuantity == 0 ? 0 : Math.Round(p.StockValue / p.StockQuantity, 2));

    public Task<List<AccountResponse>> GetAccountsAsync(CancellationToken ct) =>
        db.Accounts.AsNoTracking().OrderBy(a => a.Code).Select(ToAccount).ToListAsync(ct);

    public async Task<AccountResponse> CreateAccountAsync(
        CreateAccountRequest request, CancellationToken ct)
    {
        if (await db.Accounts.AnyAsync(a => a.Code == request.Code, ct))
            throw new ConflictException($"Kode akun {request.Code} sudah dipakai.");

        var account = new Account
        {
            Code = request.Code,
            Name = request.Name.Trim(),
            Type = request.Type
        };
        db.Accounts.Add(account);
        await db.SaveChangesAsync(ct);

        return ToAccount.Compile()(account);
    }

    public Task<List<PartnerResponse>> GetPartnersAsync(PartnerType? type, CancellationToken ct) =>
        db.Partners.AsNoTracking()
            .Where(p => type == null || p.Type == type)
            .OrderBy(p => p.Name)
            .Select(p => new PartnerResponse(p.Id, p.Type, p.Name, p.Phone))
            .ToListAsync(ct);

    public async Task<PartnerResponse> CreatePartnerAsync(
        CreatePartnerRequest request, CancellationToken ct)
    {
        var name = request.Name.Trim();

        if (await db.Partners.AnyAsync(p => p.Type == request.Type && p.Name == name, ct))
            throw new ConflictException($"{name} sudah terdaftar.");

        var partner = new Partner { Type = request.Type, Name = name, Phone = request.Phone?.Trim() };
        db.Partners.Add(partner);
        await db.SaveChangesAsync(ct);

        return new PartnerResponse(partner.Id, partner.Type, partner.Name, partner.Phone);
    }

    public Task<List<ProductResponse>> GetProductsAsync(CancellationToken ct) =>
        db.Products.AsNoTracking().OrderBy(p => p.Code).Select(ToProduct).ToListAsync(ct);

    public async Task<ProductResponse> CreateProductAsync(
        CreateProductRequest request, CancellationToken ct)
    {
        var code = request.Code.Trim().ToUpperInvariant();

        if (await db.Products.AnyAsync(p => p.Code == code, ct))
            throw new ConflictException($"Kode barang {code} sudah dipakai.");

        var product = new Product
        {
            Code = code,
            Name = request.Name.Trim(),
            SellingPrice = request.SellingPrice
        };
        db.Products.Add(product);
        await db.SaveChangesAsync(ct);

        return await GetProductAsync(product.Id, ct);
    }

    public async Task<StockCard> GetStockCardAsync(int productId, CancellationToken ct)
    {
        var product = await GetProductAsync(productId, ct);
        var lines = await db.StockMovements.AsNoTracking()
            .Where(m => m.ProductId == productId)
            .OrderBy(m => m.Id)
            .Select(m => new StockCardLine(
                m.Date, m.InvoiceId, m.Invoice.Number, m.Quantity, m.Value,
                m.BalanceQuantity, m.BalanceValue))
            .ToListAsync(ct);

        return new StockCard(product, lines);
    }

    private async Task<ProductResponse> GetProductAsync(int id, CancellationToken ct) =>
        await db.Products.AsNoTracking().Where(p => p.Id == id).Select(ToProduct)
            .FirstOrDefaultAsync(ct)
        ?? throw new NotFoundException("Barang tidak ditemukan.");
}
