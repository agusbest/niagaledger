using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NiagaLedger.Api.Common;
using NiagaLedger.Api.DTOs;
using NiagaLedger.Api.Models;
using NiagaLedger.Api.Services;

namespace NiagaLedger.Api.Controllers;

[ApiController]
[Route("api/journals")]
[Authorize(Roles = Roles.Accounting)]
public class JournalsController(JournalService service) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<JournalListItem>> GetAll(
        DateOnly? from,
        DateOnly? to,
        JournalSource? source,
        CancellationToken ct,
        int page = 1,
        int pageSize = 20) =>
        service.GetAsync(from, to, source, page, pageSize, ct);

    [HttpGet("{id:int}")]
    public Task<JournalResponse> GetById(int id, CancellationToken ct) =>
        service.GetByIdAsync(id, ct);

    [HttpPost]
    public async Task<ActionResult<JournalResponse>> Create(
        CreateJournalRequest request, CancellationToken ct)
    {
        var journal = await service.CreateAsync(request, User.GetUserId(), ct);
        return CreatedAtAction(nameof(GetById), new { id = journal.Id }, journal);
    }

    [HttpPost("{id:int}/reverse")]
    public Task<JournalResponse> Reverse(
        int id, ReverseJournalRequest request, CancellationToken ct) =>
        service.ReverseAsync(id, request, User.GetUserId(), ct);
}
