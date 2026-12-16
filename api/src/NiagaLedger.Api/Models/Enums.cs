namespace NiagaLedger.Api.Models;

public enum AccountType
{
    Asset,
    Liability,
    Equity,
    Revenue,
    Expense
}

public enum PartnerType
{
    Customer,
    Supplier
}

public enum InvoiceType
{
    Sales,
    Purchase
}

public enum InvoiceStatus
{
    Unpaid,
    PartiallyPaid,
    Paid
}

public enum JournalSource
{
    Manual,
    Sales,
    Purchase,
    Receipt,
    Disbursement,
    Reversal
}

public static class Roles
{
    public const string Staff = "Staff";
    public const string Accountant = "Accountant";
    public const string Manager = "Manager";

    /// <summary>Roles that may write journals and read financial reports.</summary>
    public const string Accounting = Accountant + "," + Manager;
}
