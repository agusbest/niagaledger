using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NiagaLedger.Api.Common;
using NiagaLedger.Api.DTOs;
using NiagaLedger.Api.Models;
using NiagaLedger.Api.Services;

namespace NiagaLedger.Api.Controllers;

[ApiController]
[Route("api/periods")]
[Authorize(Roles = Roles.Accounting)]
public class PeriodsController(PeriodService service) : ControllerBase
{
    [HttpGet]
    public Task<List<PeriodResponse>> GetAll(CancellationToken ct) => service.GetAsync(ct);

    [HttpPost("{year:int}/{month:int}/close")]
    [Authorize(Roles = Roles.Manager)]
    public async Task<IActionResult> Close(
        [Range(2000, 2100)] int year, [Range(1, 12)] int month, CancellationToken ct)
    {
        await service.SetClosedAsync(year, month, true, User.GetUserId(), ct);
        return NoContent();
    }

    [HttpPost("{year:int}/{month:int}/reopen")]
    [Authorize(Roles = Roles.Manager)]
    public async Task<IActionResult> Reopen(
        [Range(2000, 2100)] int year, [Range(1, 12)] int month, CancellationToken ct)
    {
        await service.SetClosedAsync(year, month, false, User.GetUserId(), ct);
        return NoContent();
    }
}
