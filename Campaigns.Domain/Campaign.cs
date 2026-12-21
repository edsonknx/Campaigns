namespace Campaigns.Domain;

public sealed class Campaign
{
    private Campaign() { } // EF Core

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public decimal TotalBudget { get; private set; }
    public decimal ConsumedBudget { get; private set; }
    public DateTimeOffset StartDate { get; private set; }
    public DateTimeOffset EndDate { get; private set; }
    public CampaignStatus Status { get; private set; }

    public static Campaign Create(string name, decimal totalBudget,
        DateTimeOffset startDate, DateTimeOffset endDate)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 3)
            throw new DomainException("El nom ha de tenir com a mínim 3 caràcters.");
        if (totalBudget <= 0)
            throw new DomainException("El pressupost total ha de ser superior a zero.");
        if (decimal.Round(totalBudget, 2) != totalBudget)
            throw new DomainException("El pressupost total ha de tenir com a màxim dos decimals.");
        if (endDate <= startDate)
            throw new DomainException("La data de finalització ha de ser posterior a la data d'inici.");

        return new Campaign
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            TotalBudget = decimal.Round(totalBudget, 2, MidpointRounding.ToEven),
            ConsumedBudget = 0m,
            StartDate = startDate,
            EndDate = endDate,
            Status = CampaignStatus.ESBORRANY
        };
    }

    public void ChangeStatus(CampaignStatus newStatus, DateTimeOffset now)
    {
        if (Status == CampaignStatus.FINALITZADA)
            throw new DomainException("Una campanya finalitzada no pot canviar d'estat.");
        if (newStatus is not (CampaignStatus.ACTIVA or CampaignStatus.PAUSADA))
            throw new DomainException("Només es pot canviar manualment a ACTIVA o PAUSADA.");

        if (newStatus == CampaignStatus.ACTIVA)
        {
            if (now > EndDate)
                throw new DomainException("No es pot activar una campanya caducada.");
            if (ConsumedBudget >= TotalBudget)
                throw new DomainException("No hi ha pressupost disponible per activar la campanya.");
        }

        Status = newStatus;
    }

    public void Consume(decimal amount, DateTimeOffset now)
    {
        if (amount <= 0)
            throw new DomainException("L'import a consumir ha de ser superior a zero.");
        if (decimal.Round(amount, 2) != amount)
            throw new DomainException("L'import ha de tenir com a màxim dos decimals.");
        if (Status != CampaignStatus.ACTIVA)
            throw new DomainException("Només es pot consumir pressupost d'una campanya activa.");
        if (now < StartDate || now > EndDate)
            throw new DomainException("La campanya no es troba dins del període de vigència.");
        if (ConsumedBudget + amount > TotalBudget)
            throw new DomainException("El consum supera el pressupost disponible.");

        ConsumedBudget = decimal.Round(ConsumedBudget + amount, 2, MidpointRounding.ToEven);
        if (ConsumedBudget == TotalBudget)
            Status = CampaignStatus.FINALITZADA;
    }
}
