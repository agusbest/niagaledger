namespace NiagaLedger.Api.Models;

public class Partner
{
    public int Id { get; set; }
    public PartnerType Type { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
}

public class Product
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal SellingPrice { get; set; }

    // Quantity and total value are stored. The average cost follows from them, so rounding
    // never makes the stock value drift away from the inventory account.
    public int StockQuantity { get; set; }
    public decimal StockValue { get; set; }
}

/// <summary>One line of the stock card. Outgoing movements are negative.</summary>
public class StockMovement
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int InvoiceId { get; set; }
    public Invoice Invoice { get; set; } = null!;
    public DateOnly Date { get; set; }
    public int Quantity { get; set; }
    public decimal Value { get; set; }
    public int BalanceQuantity { get; set; }
    public decimal BalanceValue { get; set; }
}

public class Invoice
{
    public int Id { get; set; }
    public InvoiceType Type { get; set; }
    public string Number { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public DateOnly DueDate { get; set; }
    public int PartnerId { get; set; }
    public Partner Partner { get; set; } = null!;
    public decimal Subtotal { get; set; }
    public decimal VatRatePercent { get; set; }
    public decimal VatAmount { get; set; }
    public decimal Total { get; set; }
    public decimal PaidAmount { get; set; }
    public int JournalEntryId { get; set; }
    public JournalEntry JournalEntry { get; set; } = null!;
    public ICollection<InvoiceLine> Lines { get; set; } = new List<InvoiceLine>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}

public class InvoiceLine
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public Invoice Invoice { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Amount { get; set; }
}

public class Payment
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public Invoice Invoice { get; set; } = null!;
    public DateOnly Date { get; set; }
    public decimal Amount { get; set; }
    public int CashAccountId { get; set; }
    public Account CashAccount { get; set; } = null!;
    public int JournalEntryId { get; set; }
    public JournalEntry JournalEntry { get; set; } = null!;
}
