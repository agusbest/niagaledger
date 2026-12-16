using Microsoft.EntityFrameworkCore;
using NiagaLedger.Api.Common;
using NiagaLedger.Api.Data;
using NiagaLedger.Api.DTOs;
using NiagaLedger.Api.Models;

namespace NiagaLedger.Api.Services;

public class PeriodService(AppDbContext db, LedgerService ledger, SiteClock clock)
{
    /// <summary>Months that have journals, newest first.</summary>
    public async Task<List<PeriodResponse>> GetAsync(CancellationToken ct)
    {
        var months = await db.JournalEntries
            .GroupBy(j => new { j.Date.Year, j.Date.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
            .ToListAsync(ct);

        var periods = await db.AccountingPeriods.AsNoTracking()
            .Include(p => p.ChangedBy)
            .ToDictionaryAsync(p => (p.Year, p.Month), ct);

        return months
            .OrderByDescending(m => m.Year).ThenByDescending(m => m.Month)
            .Select(m =>
            {
                var period = periods.GetValueOrDefault((m.Year, m.Month));
                return new PeriodResponse(
                    m.Year, m.Month, period?.IsClosed ?? false, m.Count,
                    period?.ChangedBy.FullName, period?.ChangedAt);
            })
            .ToList();
    }

    public Task SetClosedAsync(int year, int month, bool closed, int userId, CancellationToken ct) =>
        // Same lock as posting: no journal can slip into a month while it is being closed
        ledger.InPostingTransactionAsync(async () =>
        {
            var today = clock.Today;

            if (closed && new DateOnly(year, month, 1) >= new DateOnly(today.Year, today.Month, 1))
                throw new BusinessRuleException("Bulan yang belum berakhir tidak bisa ditutup.");

            var period = await db.AccountingPeriods
                .FirstOrDefaultAsync(p => p.Year == year && p.Month == month, ct);

            if (period is null)
            {
                period = new AccountingPeriod { Year = year, Month = month };
                db.AccountingPeriods.Add(period);
            }

            period.IsClosed = closed;
            period.ChangedById = userId;
            period.ChangedAt = clock.UtcNow;
            return await db.SaveChangesAsync(ct);
        }, ct);
}
