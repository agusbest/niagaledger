using System.Globalization;
using NiagaLedger.Api.Common;

namespace NiagaLedger.Api.Domain;

public record PostingLine(int AccountId, decimal Debit, decimal Credit);

/// <summary>Double-entry rules. No database, so they are easy to unit test.</summary>
public static class JournalRules
{
    public static void Validate(IReadOnlyCollection<PostingLine> lines)
    {
        if (lines.Count < 2)
            throw new BusinessRuleException("Jurnal minimal terdiri dari dua baris.");

        foreach (var line in lines)
        {
            if (line.Debit < 0 || line.Credit < 0)
                throw new BusinessRuleException("Debit dan kredit tidak boleh negatif.");

            if (line.Debit > 0 == line.Credit > 0)
                throw new BusinessRuleException("Setiap baris diisi debit saja atau kredit saja.");

            if (Money.Round(line.Debit) != line.Debit || Money.Round(line.Credit) != line.Credit)
                throw new BusinessRuleException("Nominal maksimal dua angka desimal.");
        }

        var debit = lines.Sum(l => l.Debit);
        var credit = lines.Sum(l => l.Credit);

        if (debit != credit)
            throw new BusinessRuleException(
                $"Jurnal tidak seimbang. Selisih debit dan kredit: {Money.Text(Math.Abs(debit - credit))}.");
    }

    public static List<PostingLine> Reverse(IEnumerable<PostingLine> lines) =>
        lines.Select(l => new PostingLine(l.AccountId, l.Credit, l.Debit)).ToList();
}

public static class Money
{
    private static readonly NumberFormatInfo Indonesian = new()
    {
        NumberGroupSeparator = ".",
        NumberDecimalSeparator = ","
    };

    /// <summary>1850000.5 -> "1.850.000,5", for messages shown to the user.</summary>
    public static string Text(decimal value) => value.ToString("#,0.##", Indonesian);

    public static decimal Round(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
