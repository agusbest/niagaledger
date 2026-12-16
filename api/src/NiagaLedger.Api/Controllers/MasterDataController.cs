using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NiagaLedger.Api.DTOs;
using NiagaLedger.Api.Models;
using NiagaLedger.Api.Services;

namespace NiagaLedger.Api.Controllers;

[ApiController]
[Route("api")]
public class MasterDataController(MasterDataService service) : ControllerBase
{
    [HttpGet("accounts")]
    public Task<List<AccountResponse>> GetAccounts(CancellationToken ct) =>
        service.GetAccountsAsync(ct);

    [HttpPost("accounts")]
    [Authorize(Roles = Roles.Accounting)]
    public async Task<ActionResult<AccountResponse>> CreateAccount(
        CreateAccountRequest request, CancellationToken ct) =>
        StatusCode(201, await service.CreateAccountAsync(request, ct));

    [HttpGet("partners")]
    public Task<List<PartnerResponse>> GetPartners(PartnerType? type, CancellationToken ct) =>
        service.GetPartnersAsync(type, ct);

    [HttpPost("partners")]
    public async Task<ActionResult<PartnerResponse>> CreatePartner(
        CreatePartnerRequest request, CancellationToken ct) =>
        StatusCode(201, await service.CreatePartnerAsync(request, ct));

    [HttpGet("products")]
    public Task<List<ProductResponse>> GetProducts(CancellationToken ct) =>
        service.GetProductsAsync(ct);

    [HttpPost("products")]
    public async Task<ActionResult<ProductResponse>> CreateProduct(
        CreateProductRequest request, CancellationToken ct) =>
        StatusCode(201, await service.CreateProductAsync(request, ct));

    [HttpGet("products/{id:int}/stock-card")]
    public Task<StockCard> GetStockCard(int id, CancellationToken ct) =>
        service.GetStockCardAsync(id, ct);
}
