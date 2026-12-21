using Campaigns.Domain;
using System.ComponentModel.DataAnnotations;

namespace Campaigns.Api.Contracts;

public sealed record CreateCampaignRequest(
    [property: Required, MinLength(3), MaxLength(200)] string Name,
    [property: Range(typeof(decimal), "0.01", "999999999")] decimal TotalBudget,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate);

public sealed record ChangeStatusRequest(CampaignStatus Status);
public sealed record ConsumeBudgetRequest([property: Range(typeof(decimal), "0.01", "999999999")] decimal Amount);

public sealed record CampaignResponse(
    Guid Id, string Name, decimal TotalBudget, decimal ConsumedBudget,
    DateTimeOffset StartDate, DateTimeOffset EndDate, CampaignStatus Status)
{
    public static CampaignResponse From(Campaigns.Domain.Campaign campaign) => new(
        campaign.Id, campaign.Name, campaign.TotalBudget, campaign.ConsumedBudget,
        campaign.StartDate, campaign.EndDate, campaign.Status);
}
