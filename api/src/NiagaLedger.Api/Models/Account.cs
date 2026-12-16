namespace NiagaLedger.Api.Models;

/// <summary>One line of the chart of accounts.</summary>
public class Account
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public AccountType Type { get; set; }

    /// <summary>Cash and bank accounts, which payments can use.</summary>
    public bool IsCash { get; set; }

    /// <summary>
    /// Receivables, payables and inventory. Their balance must match the invoices and the
    /// stock, so manual journals cannot touch them.
    /// </summary>
    public bool IsControl { get; set; }

    public bool IsActive { get; set; } = true;
}

/// <summary>Accounts that automatic journals post to.</summary>
public static class AccountCodes
{
    public const string Cash = "1101";
    public const string Bank = "1102";
    public const string Receivable = "1201";
    public const string Inventory = "1301";
    public const string VatIn = "1401";
    public const string Payable = "2101";
    public const string VatOut = "2201";
    public const string Capital = "3101";
    public const string Sales = "4101";
    public const string CostOfGoodsSold = "5101";
}
