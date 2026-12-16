using Microsoft.EntityFrameworkCore;
using NiagaLedger.Api.Common;
using NiagaLedger.Api.Data;
using NiagaLedger.Api.Domain;
using NiagaLedger.Api.DTOs;
using NiagaLedger.Api.Models;

namespace NiagaLedger.Api.Services;

public class JournalService(AppDbContext db, LedgerService ledger)
{
    public async Task<PagedResult<JournalListItem>> GetAsync(
        DateOnly? from, DateOnly? to, JournalSource? source, int page, int pageSize,
        CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.JournalEntries.AsNoTracking();

        if (from.HasValue)
            query = query.Where(j => j.Date >= from);

        if (to.HasValue)
            query = query.Where(j => j.Date <= to);

        if (source.HasValue)
            query = query.Where(j => j.Source == source);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(j => j.Date).ThenByDescending(j => j.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(j => new JournalListItem(
                j.Id, j.Number, j.Date, j.Description, j.Source, j.Lines.Sum(l => l.Debit)))
            .ToListAsync(ct);

        return new PagedResult<JournalListItem>(items, page, pageSize, total);
    }

    public async Task<JournalResponse> GetByIdAsync(int id, CancellationToken ct) =>
        await db.JournalEntries
            .AsNoTracking()
            .Where(j => j.Id == id)
            .Select(j => new JournalResponse(
                j.Id, j.Number, j.Date, j.Description, j.Source,
                j.CreatedBy.FullName, j.CreatedAt,
                j.ReversalOf == null ? null : j.ReversalOf.Number,
                db.JournalEntries.Where(r => r.ReversalOfId == j.Id)
                    .Select(r => r.Number).FirstOrDefault(),
                j.Lines
                    .OrderBy(l => l.Id)
                    .Select(l => new JournalLineResponse(
                        l.Account.Code, l.Account.Name, l.Debit, l.Credit))
                    .ToList()))
            .FirstOrDefaultAsync(ct)
        ?? throw new NotFoundException("Jurnal tidak ditemukan.");

    public async Task<JournalResponse> CreateAsync(
        CreateJournalRequest request, int userId, CancellationToken ct)
    {
        var id = await ledger.InPostingTransactionAsync(async () =>
        {
            if (await FindByRequestAsync(request.RequestId!.Value, JournalSource.Manual, ct) is { } existing)
                return existing;

            var accountIds = request.Lines.Select(l => l.AccountId).ToList();

            if (await db.Accounts.AnyAsync(a => accountIds.Contains(a.Id) && a.IsControl, ct))
                throw new BusinessRuleException(
                    "Akun piutang, utang, dan persediaan hanya bisa berubah lewat faktur dan pembayaran.");

            var entry = await ledger.PostAsync(
                request.Date!.Value,
                request.Description.Trim(),
                JournalSource.Manual,
                request.Lines.Select(l => new PostingLine(l.AccountId, l.Debit, l.Credit)).ToList(),
                request.RequestId.Value,
                userId,
                ct);

            await db.SaveChangesAsync(ct);
            return entry.Id;
        }, ct);

        return await GetByIdAsync(id, ct);
    }

    /// <summary>Corrects a journal by posting its mirror image. The original stays visible.</summary>
    public async Task<JournalResponse> ReverseAsync(
        int id, ReverseJournalRequest request, int userId, CancellationToken ct)
    {
        var reversalId = await ledger.InPostingTransactionAsync(async () =>
        {
            if (await FindByRequestAsync(request.RequestId!.Value, JournalSource.Reversal, ct) is { } existing)
                return existing;

            var original = await db.JournalEntries
                .Include(j => j.Lines)
                .FirstOrDefaultAsync(j => j.Id == id, ct)
                ?? throw new NotFoundException("Jurnal tidak ditemukan.");

            if (original.Source != JournalSource.Manual)
                throw new BusinessRuleException("Hanya jurnal manual yang bisa dibalik di sini.");

            if (request.Date < original.Date)
                throw new BusinessRuleException("Tanggal pembalikan tidak boleh sebelum jurnal asal.");

            if (await db.JournalEntries.AnyAsync(j => j.ReversalOfId == id, ct))
                throw new ConflictException("Jurnal ini sudah pernah dibalik.");

            var reversal = await ledger.PostAsync(
                request.Date!.Value,
                $"Pembalikan {original.Number}",
                JournalSource.Reversal,
                JournalRules.Reverse(original.Lines
                    .OrderBy(l => l.Id)
                    .Select(l => new PostingLine(l.AccountId, l.Debit, l.Credit))),
                request.RequestId.Value,
                userId,
                ct);

            reversal.ReversalOfId = id;
            await db.SaveChangesAsync(ct);
            return reversal.Id;
        }, ct);

        return await GetByIdAsync(reversalId, ct);
    }

    private async Task<int?> FindByRequestAsync(
        Guid requestId, JournalSource source, CancellationToken ct)
    {
        var existing = await db.JournalEntries
            .Where(j => j.RequestId == requestId)
            .Select(j => new { j.Id, j.Source })
            .FirstOrDefaultAsync(ct);

        if (existing is not null && existing.Source != source)
            throw new ConflictException("RequestId sudah dipakai transaksi lain.");

        return existing?.Id;
    }
}
