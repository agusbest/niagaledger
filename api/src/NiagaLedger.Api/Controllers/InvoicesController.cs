using Microsoft.AspNetCore.Mvc;
using NiagaLedger.Api.Common;
using NiagaLedger.Api.DTOs;
using NiagaLedger.Api.Models;
using NiagaLedger.Api.Services;

namespace NiagaLedger.Api.Controllers;

[ApiController]
[Route("api/invoices")]
public class InvoicesController(InvoiceService service) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<InvoiceListItem>> GetAll(
        CancellationToken ct,
        InvoiceType type = InvoiceType.Sales,
        bool openOnly = false,
        int page = 1,
        int pageSize = 20) =>
        service.GetAsync(type, openOnly, page, pageSize, ct);

    [HttpGet("{id:int}")]
    public Task<InvoiceResponse> GetById(int id, CancellationToken ct) =>
        service.GetByIdAsync(id, ct);

    [HttpPost]
    public async Task<ActionResult<InvoiceResponse>> Create(
        CreateInvoiceRequest request, CancellationToken ct)
    {
        var invoice = await service.CreateAsync(request, User.GetUserId(), ct);
        return CreatedAtAction(nameof(GetById), new { id = invoice.Id }, invoice);
    }

    [HttpPost("{id:int}/payments")]
    public Task<InvoiceResponse> Pay(int id, CreatePaymentRequest request, CancellationToken ct) =>
        service.PayAsync(id, request, User.GetUserId(), ct);
}
