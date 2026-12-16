using NiagaLedger.Api.Models;

namespace NiagaLedger.Api.DTOs;

/// <summary>Balances are debit minus credit: positive is a debit balance.</summary>
public record TrialBalanceRow(
    int AccountId, string Code, string Name, AccountType Type,
    decimal Opening, decimal Debit, decimal Credit, decimal Closing);

public record TrialBalance(
    DateOnly From, DateOnly To, decimal TotalDebit, decimal TotalCredit,
    IReadOnlyList<TrialBalanceRow> Rows);

public class LedgerLine
{
    public int JournalId { get; set; }
    public string JournalNumber { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public decimal Balance { get; set; }
}

public record GeneralLedger(
    string Code, string Name, AccountType Type, DateOnly From, DateOnly To,
    decimal Opening, decimal Closing, IReadOnlyList<LedgerLine> Lines);

/// <summary>Amounts follow the normal side of the section, so they are usually positive.</summary>
public record ReportRow(string Code, string Name, decimal Amount);

public record ProfitLoss(
    DateOnly From, DateOnly To,
    IReadOnlyList<ReportRow> Revenue, decimal TotalRevenue,
    decimal CostOfGoodsSold, decimal GrossProfit,
    IReadOnlyList<ReportRow> Expenses, decimal TotalExpenses,
    decimal NetProfit);

public record BalanceSheet(
    DateOnly AsOf,
    IReadOnlyList<ReportRow> Assets, decimal TotalAssets,
    IReadOnlyList<ReportRow> Liabilities, decimal TotalLiabilities,
    IReadOnlyList<ReportRow> Equity,
    decimal PriorYearsProfit, decimal CurrentYearProfit, decimal TotalEquity,
    bool IsBalanced);

public record AgingRow(
    string PartnerName, decimal NotDue, decimal Days1To30, decimal Days31To60,
    decimal Over60, decimal Total);

public record ReconciliationRow(
    string Name, decimal LedgerBalance, decimal DetailBalance, decimal Difference);
