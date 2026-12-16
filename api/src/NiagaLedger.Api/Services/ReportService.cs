using Microsoft.EntityFrameworkCore;
using NiagaLedger.Api.Common;
using NiagaLedger.Api.Data;
using NiagaLedger.Api.DTOs;
using NiagaLedger.Api.Models;

namespace NiagaLedger.Api.Services;

/// <summary>All financial reports are calculated from journal lines, the single source of truth.</summary>
public class ReportService(AppDbContext db, SiteClock clock)
{
    public async Task<TrialBalance> GetTrialBalanceAsync(
        DateOnly from, DateOnly to, CancellationToken ct)
    {
        EnsurePeriod(from, to);

        var sums = await db.JournalLines.AsNoTracking()
            .Where(l => l.JournalEntry.Date <= to)
            .GroupBy(l => l.AccountId)
            .Select(g => new
            {
                AccountId = g.Key,
                Opening = g.Sum(l => l.JournalEntry.Date < from ? l.Debit - l.Credit : 0),
                Debit = g.Sum(l => l.JournalEntry.Date >= from ? l.Debit : 0),
                Credit = g.Sum(l => l.JournalEntry.Date >= from ? l.Credit : 0)
            })
            .ToDictionaryAsync(s => s.AccountId, ct);

        var accounts = await db.Accounts.AsNoTracking().OrderBy(a => a.Code).ToListAsync(ct);

        var rows = accounts
            .Where(a => sums.ContainsKey(a.Id))
            .Select(a =>
            {
                var s = sums[a.Id];
                return new TrialBalanceRow(
                    a.Id, a.Code, a.Name, a.Type,
                    s.Opening, s.Debit, s.Credit, s.Opening + s.Debit - s.Credit);
            })
            .ToList();

        return new TrialBalance(from, to, rows.Sum(r => r.Debit), rows.Sum(r => r.Credit), rows);
    }

    public async Task<GeneralLedger> GetGeneralLedgerAsync(
        int accountId, DateOnly from, DateOnly to, CancellationToken ct)
    {
        EnsurePeriod(from, to);

        var account = await db.Accounts.AsNoTracking().FirstOrDefaultAsync(a => a.Id == accountId, ct)
            ?? throw new NotFoundException("Akun tidak ditemukan.");

        var opening = await db.JournalLines
            .Where(l => l.AccountId == accountId && l.JournalEntry.Date < from)
            .SumAsync(l => l.Debit - l.Credit, ct);

        // Interpolated values are sent as SQL parameters, not as text
        var lines = await db.Database.SqlQuery<LedgerLine>($"""
            SELECT j."Id"          AS "JournalId",
                   j."Number"      AS "JournalNumber",
                   j."Date",
                   j."Description",
                   l."Debit",
                   l."Credit",
                   {opening} + SUM(l."Debit" - l."Credit") OVER (
                       ORDER BY j."Date", j."Id", l."Id") AS "Balance"
            FROM "JournalLines" l
            JOIN "JournalEntries" j ON j."Id" = l."JournalEntryId"
            WHERE l."AccountId" = {accountId}
              AND j."Date" BETWEEN {from} AND {to}
            ORDER BY j."Date", j."Id", l."Id"
            """).ToListAsync(ct);

        return new GeneralLedger(
            account.Code, account.Name, account.Type, from, to,
            opening, lines.Count > 0 ? lines[^1].Balance : opening, lines);
    }

    public async Task<ProfitLoss> GetProfitLossAsync(DateOnly from, DateOnly to, CancellationToken ct)
    {
        EnsurePeriod(from, to);

        var balances = await GetBalancesAsync(from, to, ct);

        var revenue = Rows(balances, AccountType.Revenue, -1);
        var allExpenses = Rows(balances, AccountType.Expense, 1);
        var cogs = allExpenses.Where(e => e.Code == AccountCodes.CostOfGoodsSold).Sum(e => e.Amount);
        var expenses = allExpenses.Where(e => e.Code != AccountCodes.CostOfGoodsSold).ToList();

        var totalRevenue = revenue.Sum(r => r.Amount);
        var totalExpenses = expenses.Sum(e => e.Amount);

        return new ProfitLoss(
            from, to, revenue, totalRevenue, cogs, totalRevenue - cogs,
            expenses, totalExpenses, totalRevenue - cogs - totalExpenses);
    }

    public async Task<BalanceSheet> GetBalanceSheetAsync(DateOnly asOf, CancellationToken ct)
    {
        var all = await GetBalancesAsync(null, asOf, ct);
        var thisYear = await GetBalancesAsync(new DateOnly(asOf.Year, 1, 1), asOf, ct);

        var assets = Rows(all, AccountType.Asset, 1);
        var liabilities = Rows(all, AccountType.Liability, -1);
        var equity = Rows(all, AccountType.Equity, -1);

        // Profit is derived, so the report is right without a year-end closing journal
        var allProfit = Profit(all);
        var yearProfit = Profit(thisYear);

        var totalAssets = assets.Sum(a => a.Amount);
        var totalLiabilities = liabilities.Sum(l => l.Amount);
        var totalEquity = equity.Sum(e => e.Amount) + allProfit;

        return new BalanceSheet(
            asOf, assets, totalAssets, liabilities, totalLiabilities,
            equity, allProfit - yearProfit, yearProfit, totalEquity,
            totalAssets == totalLiabilities + totalEquity);
    }

    /// <summary>Open invoices by days overdue, as of today.</summary>
    public async Task<List<AgingRow>> GetAgingAsync(InvoiceType type, CancellationToken ct)
    {
        var today = clock.Today;
        var open = await db.Invoices.AsNoTracking()
            .Where(i => i.Type == type && i.PaidAmount < i.Total)
            .Select(i => new { i.Partner.Name, i.DueDate, Amount = i.Total - i.PaidAmount })
            .ToListAsync(ct);

        return open
            .GroupBy(i => i.Name)
            .Select(g =>
            {
                decimal Between(int min, int max) => g
                    .Where(i => today.DayNumber - i.DueDate.DayNumber is var days && days >= min && days <= max)
                    .Sum(i => i.Amount);

                return new AgingRow(
                    g.Key, Between(int.MinValue, 0), Between(1, 30), Between(31, 60),
                    Between(61, int.MaxValue), g.Sum(i => i.Amount));
            })
            .OrderByDescending(r => r.Total)
            .ToList();
    }

    /// <summary>Compares control accounts with the invoices and stock behind them.</summary>
    public async Task<List<ReconciliationRow>> GetReconciliationAsync(CancellationToken ct)
    {
        // One snapshot, so a posting between the queries cannot cause a false difference
        await using var transaction = await db.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.RepeatableRead, ct);

        var ledger = await db.JournalLines
            .Where(l => l.Account.IsControl)
            .GroupBy(l => l.Account.Code)
            .Select(g => new { Code = g.Key, Balance = g.Sum(l => l.Debit - l.Credit) })
            .ToDictionaryAsync(x => x.Code, x => x.Balance, ct);

        Task<decimal> OpenInvoices(InvoiceType type) => db.Invoices
            .Where(i => i.Type == type)
            .SumAsync(i => i.Total - i.PaidAmount, ct);

        var receivable = await OpenInvoices(InvoiceType.Sales);
        var payable = await OpenInvoices(InvoiceType.Purchase);
        var stock = await db.Products.SumAsync(p => p.StockValue, ct);

        static ReconciliationRow Row(string name, decimal ledgerBalance, decimal detail) =>
            new(name, ledgerBalance, detail, ledgerBalance - detail);

        return
        [
            Row("Piutang usaha", ledger.GetValueOrDefault(AccountCodes.Receivable), receivable),
            Row("Utang usaha", -ledger.GetValueOrDefault(AccountCodes.Payable), payable),
            Row("Persediaan", ledger.GetValueOrDefault(AccountCodes.Inventory), stock)
        ];
    }

    private record AccountBalance(string Code, string Name, AccountType Type, decimal Balance);

    private Task<List<AccountBalance>> GetBalancesAsync(
        DateOnly? from, DateOnly to, CancellationToken ct) =>
        db.JournalLines.AsNoTracking()
            .Where(l => l.JournalEntry.Date <= to && (from == null || l.JournalEntry.Date >= from))
            .GroupBy(l => new { l.Account.Code, l.Account.Name, l.Account.Type })
            .Select(g => new AccountBalance(
                g.Key.Code, g.Key.Name, g.Key.Type, g.Sum(l => l.Debit - l.Credit)))
            .ToListAsync(ct);

    private static List<ReportRow> Rows(
        IEnumerable<AccountBalance> balances, AccountType type, int sign) =>
        balances
            .Where(b => b.Type == type && b.Balance != 0)
            .OrderBy(b => b.Code)
            .Select(b => new ReportRow(b.Code, b.Name, b.Balance * sign))
            .ToList();

    private static decimal Profit(IEnumerable<AccountBalance> balances) =>
        -balances
            .Where(b => b.Type is AccountType.Revenue or AccountType.Expense)
            .Sum(b => b.Balance);

    private static void EnsurePeriod(DateOnly from, DateOnly to)
    {
        if (from > to)
            throw new BusinessRuleException("Tanggal awal harus sebelum tanggal akhir.");
    }
}
