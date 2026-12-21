using Campaigns.Domain;

namespace Campaigns.Application;

public sealed class CampaignService(ICampaignRepository repository, TimeProvider timeProvider)
{
    public async Task<Campaign> CreateAsync(string name, decimal totalBudget,
        DateTimeOffset startDate, DateTimeOffset endDate, CancellationToken ct)
    {
        var campaign = Campaign.Create(name, totalBudget, startDate, endDate);
        await repository.AddAsync(campaign, ct);
        await repository.SaveChangesAsync(ct);
        return campaign;
    }

    public async Task<IReadOnlyList<Campaign>> GetAllAsync(CampaignStatus? status, CancellationToken ct)
        => await repository.GetAllAsync(status, ct);

    public async Task<Campaign> ChangeStatusAsync(Guid id, CampaignStatus status, CancellationToken ct)
    {
        var campaign = await GetRequiredAsync(id, ct);
        campaign.ChangeStatus(status, timeProvider.GetUtcNow());
        await repository.SaveChangesAsync(ct);
        return campaign;
    }

    public async Task<Campaign> ConsumeAsync(Guid id, decimal amount, CancellationToken ct)
    {
        var campaign = await GetRequiredAsync(id, ct);
        campaign.Consume(amount, timeProvider.GetUtcNow());
        await repository.SaveChangesAsync(ct);
        return campaign;
    }

    private async Task<Campaign> GetRequiredAsync(Guid id, CancellationToken ct)
        => await repository.GetByIdAsync(id, ct)
           ?? throw new KeyNotFoundException($"No s'ha trobat la campanya {id}.");
}
