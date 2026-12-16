using System.ComponentModel.DataAnnotations;
using NiagaLedger.Api.Models;

namespace NiagaLedger.Api.DTOs;

// ---------- Auth

public class LoginRequest
{
    [Required, StringLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Password { get; set; } = string.Empty;
}

public record LoginResponse(string Token, DateTime ExpiresAt, string FullName, string Role);

// ---------- Master data

public record AccountResponse(
    int Id, string Code, string Name, AccountType Type, bool IsCash, bool IsControl, bool IsActive);

public class CreateAccountRequest
{
    [Required, RegularExpression(@"^\d{4}$")]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [EnumDataType(typeof(AccountType))]
    public AccountType Type { get; set; }
}

public record PartnerResponse(int Id, PartnerType Type, string Name, string? Phone);

public class CreatePartnerRequest
{
    [EnumDataType(typeof(PartnerType))]
    public PartnerType Type { get; set; }

    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Phone { get; set; }
}

public record ProductResponse(
    int Id, string Code, string Name, decimal SellingPrice,
    int StockQuantity, decimal StockValue, decimal AverageCost);

public class CreateProductRequest
{
    [Required, StringLength(30)]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 1_000_000_000_000)]
    public decimal SellingPrice { get; set; }
}

public record StockCardLine(
    DateOnly Date, int InvoiceId, string InvoiceNumber, int Quantity, decimal Value,
    int BalanceQuantity, decimal BalanceValue);

public record StockCard(ProductResponse Product, IReadOnlyList<StockCardLine> Lines);

// ---------- Journals

public class JournalLineRequest
{
    [Range(1, int.MaxValue)]
    public int AccountId { get; set; }

    [Range(0, 1_000_000_000_000)]
    public decimal Debit { get; set; }

    [Range(0, 1_000_000_000_000)]
    public decimal Credit { get; set; }
}

public class CreateJournalRequest
{
    [Required]
    public Guid? RequestId { get; set; }

    [Required]
    public DateOnly? Date { get; set; }

    [Required, StringLength(200, MinimumLength = 3)]
    public string Description { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public List<JournalLineRequest> Lines { get; set; } = [];
}

public class ReverseJournalRequest
{
    [Required]
    public Guid? RequestId { get; set; }

    [Required]
    public DateOnly? Date { get; set; }
}

public record JournalListItem(
    int Id, string Number, DateOnly Date, string Description, JournalSource Source, decimal Amount);

public record JournalLineResponse(
    string AccountCode, string AccountName, decimal Debit, decimal Credit);

public record JournalResponse(
    int Id, string Number, DateOnly Date, string Description, JournalSource Source,
    string CreatedBy, DateTime CreatedAt,
    string? ReversalOf, string? ReversedBy,
    IReadOnlyList<JournalLineResponse> Lines);

// ---------- Invoices and payments

public class InvoiceLineRequest
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, 1_000_000)]
    public int Quantity { get; set; }

    [Range(0.01, 1_000_000_000_000)]
    public decimal UnitPrice { get; set; }
}

public class CreateInvoiceRequest
{
    [Required]
    public Guid? RequestId { get; set; }

    [EnumDataType(typeof(InvoiceType))]
    public InvoiceType Type { get; set; }

    [Range(1, int.MaxValue)]
    public int PartnerId { get; set; }

    [Required]
    public DateOnly? Date { get; set; }

    [Required]
    public DateOnly? DueDate { get; set; }

    public bool WithVat { get; set; }

    [Required, MinLength(1), MaxLength(100)]
    public List<InvoiceLineRequest> Lines { get; set; } = [];
}

public class CreatePaymentRequest
{
    [Required]
    public Guid? RequestId { get; set; }

    [Required]
    public DateOnly? Date { get; set; }

    [Range(0.01, 1_000_000_000_000)]
    public decimal Amount { get; set; }

    [Range(1, int.MaxValue)]
    public int CashAccountId { get; set; }
}

public record InvoiceListItem(
    int Id, InvoiceType Type, string Number, DateOnly Date, DateOnly DueDate, string PartnerName,
    decimal Total, decimal PaidAmount, decimal Outstanding, InvoiceStatus Status);

public record InvoiceLineResponse(
    string ProductCode, string ProductName, int Quantity, decimal UnitPrice, decimal Amount);

public record PaymentResponse(
    DateOnly Date, decimal Amount, string CashAccount, int JournalId, string JournalNumber);

public record InvoiceResponse(
    int Id, InvoiceType Type, string Number, DateOnly Date, DateOnly DueDate, string PartnerName,
    decimal Subtotal, decimal VatRatePercent, decimal VatAmount, decimal Total,
    decimal PaidAmount, decimal Outstanding, InvoiceStatus Status,
    int JournalId, string JournalNumber,
    IReadOnlyList<InvoiceLineResponse> Lines,
    IReadOnlyList<PaymentResponse> Payments);

// ---------- Periods

public record PeriodResponse(
    int Year, int Month, bool IsClosed, int JournalCount, string? ChangedBy, DateTime? ChangedAt);
