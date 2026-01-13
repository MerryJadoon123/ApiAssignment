using ApiAssingmet.Data.Entities;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string ApiKey { get; set; } = default!;
    public bool IsActive { get; set; } = true;

    public int TierPlanId { get; set; }
    public Tier TierPlan { get; set; } = default!;
}
