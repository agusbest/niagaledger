using NiagaLedger.Api.Common;
using NiagaLedger.Api.Domain;

namespace NiagaLedger.Tests;

public class JournalRulesTests
{
    private static PostingLine Debit(int account, decimal amount) => new(account, amount, 0);
    private static PostingLine Credit(int account, decimal amount) => new(account, 0, amount);

    [Fact]
    public void Balanced_journal_is_accepted() =>
        JournalRules.Validate([Debit(1, 111_000), Credit(2, 100_000), Credit(3, 11_000)]);

    [Fact]
    public void Unbalanced_journal_is_rejected() =>
        Assert.Throws<BusinessRuleException>(
            () => JournalRules.Validate([Debit(1, 100), Credit(2, 99.99m)]));

    [Fact]
    public void Single_line_is_rejected() =>
        Assert.Throws<BusinessRuleException>(() => JournalRules.Validate([Debit(1, 100)]));

    [Fact]
    public void Line_with_both_sides_is_rejected() =>
        Assert.Throws<BusinessRuleException>(
            () => JournalRules.Validate([new PostingLine(1, 50, 50), new PostingLine(2, 50, 50)]));

    [Fact]
    public void Line_without_amount_is_rejected() =>
        Assert.Throws<BusinessRuleException>(
            () => JournalRules.Validate([Debit(1, 100), Credit(2, 100), Debit(3, 0)]));

    [Fact]
    public void Reversal_swaps_debit_and_credit()
    {
        var reversed = JournalRules.Reverse([Debit(1, 100), Credit(2, 100)]);

        Assert.Equal(Credit(1, 100), reversed[0]);
        Assert.Equal(Debit(2, 100), reversed[1]);
    }
}
