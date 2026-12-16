using Microsoft.EntityFrameworkCore;
using NiagaLedger.Api.Common;
using NiagaLedger.Api.Data;
using NiagaLedger.Api.Domain;
using NiagaLedger.Api.Models;

namespace NiagaLedger.Api.Services;

/// <summary>The only place that writes journals. Every transaction in the system ends here.</summary>
public class LedgerService(AppDbContext db, SiteClock clock)
{
    private const long PostingLock = 20260001;

    /// <summary>
    /// Runs posting work in one database transaction, one at a time. Stock, numbering, invoice
    /// balances and period status therefore cannot change halfway through. Reads are not blocked.
    /// </summary>
    public async Task<T> InPostingTransactionAsync<T>(Func<Task<T>> work, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock({PostingLock})", ct);

        var result = await work();

        await transaction.CommitAsync(ct);
        return result;
    }

    /// <summary>Adds a validated journal. Call it inside InPostingTransactionAsync.</summary>
    public async Task<JournalEntry> PostAsync(
        DateOnly date,
        string description,
        JournalSource source,
        IReadOnlyCollection<PostingLine> lines,
        Guid requestId,
        int userId,
        CancellationToken ct)
    {
        JournalRules.Validate(lines);
        await EnsureDateIsOpenAsync(date, ct);

        var accountIds = lines.Select(l => l.AccountId).Distinct().ToList();
        var activeCount = await db.Accounts
            .CountAsync(a => accountIds.Contains(a.Id) && a.IsActive, ct);

        if (activeCount != accountIds.Count)
            throw new BusinessRuleException("Ada akun yang tidak ditemukan atau tidak aktif.");

        var entry = new JournalEntry
        {
            Number = await NextNumberAsync("JV", date, ct),
            Date = date,
            Description = description,
            Source = source,
            RequestId = requestId,
            CreatedById = userId,
            CreatedAt = clock.UtcNow,
            Lines = lines.Select(l => new JournalLine
            {
                AccountId = l.AccountId,
                Debit = l.Debit,
                Credit = l.Credit
            }).ToList()
        };

        db.JournalEntries.Add(entry);
        return entry;
    }

    public async Task<string> NextNumberAsync(string type, DateOnly date, CancellationToken ct)
    {
        var prefix = $"{type}-{date:yyyyMM}";
        var sequence = await db.NumberSequences.FindAsync([prefix], ct);

        if (sequence is null)
        {
            sequence = new NumberSequence { Prefix = prefix };
            db.NumberSequences.Add(sequence);
        }

        sequence.LastNumber++;
        return $"{prefix}-{sequence.LastNumber:0000}";
    }

    public async Task<int> AccountIdAsync(string code, CancellationToken ct) =>
        await db.Accounts.Where(a => a.Code == code).Select(a => (int?)a.Id).FirstOrDefaultAsync(ct)
        ?? throw new InvalidOperationException($"Account {code} is missing from the chart of accounts.");

    private async Task EnsureDateIsOpenAsync(DateOnly date, CancellationToken ct)
    {
        if (date > clock.Today)
            throw new BusinessRuleException("Tanggal transaksi tidak boleh di masa depan.");

        if (await db.AccountingPeriods.AnyAsync(
            p => p.Year == date.Year && p.Month == date.Month && p.IsClosed, ct))
            throw new BusinessRuleException($"Periode {date:MM/yyyy} sudah ditutup.");
    }
}
