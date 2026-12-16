namespace NiagaLedger.Api.Models;

/// <summary>A month whose status was changed at least once. No row means open.</summary>
public class AccountingPeriod
{
    public int Id { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public bool IsClosed { get; set; }
    public int ChangedById { get; set; }
    public User ChangedBy { get; set; } = null!;
    public DateTime ChangedAt { get; set; }
}

/// <summary>Last number used per document prefix and month, for example "JV-202601".</summary>
public class NumberSequence
{
    public string Prefix { get; set; } = string.Empty;
    public int LastNumber { get; set; }
}
