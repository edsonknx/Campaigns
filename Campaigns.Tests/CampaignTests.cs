using Xunit;
using Campaigns.Domain;

namespace Campaigns.Tests;

public sealed class CampaignTests
{
    private static readonly DateTimeOffset Start = new(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset End = new(2026, 8, 31, 23, 59, 59, TimeSpan.Zero);
    private static Campaign Create() => Campaign.Create("Campanya Estiu", 100m, Start, End);

    [Fact]
    public void Create_SetsDraftAndZeroConsumedBudget()
    {
        var campaign = Create();
        Assert.Equal(CampaignStatus.ESBORRANY, campaign.Status);
        Assert.Equal(0m, campaign.ConsumedBudget);
    }

    [Theory]
    [InlineData("", 100)]
    [InlineData("ab", 100)]
    [InlineData("Valid", 0)]
    [InlineData("Valid", -1)]
    public void Create_RejectsInvalidNameOrBudget(string name, decimal budget)
        => Assert.Throws<DomainException>(() => Campaign.Create(name, budget, Start, End));

    [Fact]
    public void Create_RejectsEndDateBeforeOrEqualStartDate()
        => Assert.Throws<DomainException>(() => Campaign.Create("Valid", 10, Start, Start));

    [Fact]
    public void ChangeStatus_ActivatesDraft()
    {
        var campaign = Create();
        campaign.ChangeStatus(CampaignStatus.ACTIVA, Start);
        Assert.Equal(CampaignStatus.ACTIVA, campaign.Status);
    }

    [Fact]
    public void Consume_RejectsWhenCampaignIsNotActive()
        => Assert.Throws<DomainException>(() => Create().Consume(10, Start));

    [Fact]
    public void Consume_RejectsAmountAboveRemainingBudget()
    {
        var campaign = Create();
        campaign.ChangeStatus(CampaignStatus.ACTIVA, Start);
        Assert.Throws<DomainException>(() => campaign.Consume(100.01m, Start));
        Assert.Equal(0m, campaign.ConsumedBudget); // operation is atomic
    }

    [Fact]
    public void Consume_ExactBudgetFinalizesCampaign()
    {
        var campaign = Create();
        campaign.ChangeStatus(CampaignStatus.ACTIVA, Start);
        campaign.Consume(100m, Start);
        Assert.Equal(100m, campaign.ConsumedBudget);
        Assert.Equal(CampaignStatus.FINALITZADA, campaign.Status);
    }

    [Fact]
    public void FinalizedCampaignCannotBeReactivated()
    {
        var campaign = Create();
        campaign.ChangeStatus(CampaignStatus.ACTIVA, Start);
        campaign.Consume(100m, Start);
        Assert.Throws<DomainException>(() => campaign.ChangeStatus(CampaignStatus.ACTIVA, Start));
    }

    [Fact]
    public void Consume_RejectsOutsideValidityPeriod()
    {
        var campaign = Create();
        campaign.ChangeStatus(CampaignStatus.ACTIVA, Start);
        Assert.Throws<DomainException>(() => campaign.Consume(1m, End.AddTicks(1)));
    }
}
