using Campaigns.Domain;
using Microsoft.EntityFrameworkCore;

namespace Campaigns.Infrastructure;

public sealed class CampaignsDbContext(DbContextOptions<CampaignsDbContext> options) : DbContext(options)
{
    public DbSet<Campaign> Campaigns => Set<Campaign>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Campaign>();
        entity.HasKey(x => x.Id);
        entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
        entity.Property(x => x.TotalBudget).HasPrecision(18, 2);
        entity.Property(x => x.ConsumedBudget).HasPrecision(18, 2);
        entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        entity.HasIndex(x => x.Status);
    }
}
