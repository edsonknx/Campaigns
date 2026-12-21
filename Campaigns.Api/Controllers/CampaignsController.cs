using Campaigns.Api.Contracts;
using Campaigns.Application;
using Campaigns.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Campaigns.Api.Controllers;

[ApiController]
[Route("campaigns")]
public sealed class CampaignsController(CampaignService service) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<CampaignResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<CampaignResponse>> Create(
        CreateCampaignRequest request, CancellationToken ct)
    {
        var campaign = await service.CreateAsync(request.Name, request.TotalBudget,
            request.StartDate, request.EndDate, ct);
        var response = CampaignResponse.From(campaign);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CampaignResponse>>> GetAll(
        [FromQuery] CampaignStatus? estat, CancellationToken ct)
    {
        var campaigns = await service.GetAllAsync(estat, ct);
        return Ok(campaigns.Select(CampaignResponse.From));
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<CampaignResponse>> ChangeStatus(
        Guid id, ChangeStatusRequest request, CancellationToken ct)
    {
        var campaign = await service.ChangeStatusAsync(id, request.Status, ct);
        return Ok(CampaignResponse.From(campaign));
    }

    [HttpPost("{id:guid}/consume")]
    public async Task<ActionResult<CampaignResponse>> Consume(
        Guid id, ConsumeBudgetRequest request, CancellationToken ct)
    {
        var campaign = await service.ConsumeAsync(id, request.Amount, ct);
        return Ok(CampaignResponse.From(campaign));
    }
}
