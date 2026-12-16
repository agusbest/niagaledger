using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NiagaLedger.Api.DTOs;
using NiagaLedger.Api.Models;
using NiagaLedger.Api.Services;

namespace NiagaLedger.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = Roles.Accounting)]
public class ReportsController(ReportService service) : ControllerBase
{
    [HttpGet("trial-balance")]
    public Task<TrialBalance> TrialBalance(
        [Required] DateOnly? from, [Required] DateOnly? to, CancellationToken ct) =>
        service.GetTrialBalanceAsync(from!.Value, to!.Value, ct);

    [HttpGet("general-ledger")]
    public Task<GeneralLedger> GeneralLedger(
        [Required] int? accountId, [Required] DateOnly? from, [Required] DateOnly? to,
        CancellationToken ct) =>
        service.GetGeneralLedgerAsync(accountId!.Value, from!.Value, to!.Value, ct);

    [HttpGet("profit-loss")]
    public Task<ProfitLoss> ProfitLoss(
        [Required] DateOnly? from, [Required] DateOnly? to, CancellationToken ct) =>
        service.GetProfitLossAsync(from!.Value, to!.Value, ct);

    [HttpGet("balance-sheet")]
    public Task<BalanceSheet> BalanceSheet([Required] DateOnly? asOf, CancellationToken ct) =>
        service.GetBalanceSheetAsync(asOf!.Value, ct);

    [HttpGet("aging")]
    public Task<List<AgingRow>> Aging(
        CancellationToken ct, InvoiceType type = InvoiceType.Sales) =>
        service.GetAgingAsync(type, ct);

    [HttpGet("reconciliation")]
    public Task<List<ReconciliationRow>> Reconciliation(CancellationToken ct) =>
        service.GetReconciliationAsync(ct);
}
