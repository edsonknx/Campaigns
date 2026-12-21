using Campaigns.Application;
using Campaigns.Domain;
using Microsoft.EntityFrameworkCore;

namespace Campaigns.Infrastructure;

public sealed class CampaignRepository(CampaignsDbContext db) : ICampaignRepository
{
    public async Task AddAsync(Campaign campaign, CancellationToken ct)
        => await db.Campaigns.AddAsync(campaign, ct);

    public Task<Campaign?> GetByIdAsync(Guid id, CancellationToken ct)
        => db.Campaigns.SingleOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<Campaign>> GetAllAsync(CampaignStatus? status, CancellationToken ct)
    {
        var query = db.Campaigns.AsNoTracking().AsQueryable();
        if (status.HasValue) query = query.Where(x => x.Status == status.Value);
        return await query.ToListAsync(ct);
    }

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
