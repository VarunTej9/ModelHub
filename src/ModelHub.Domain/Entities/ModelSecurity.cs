using ModelHub.Domain.ValueObjects;

namespace ModelHub.Domain.Entities;

public sealed class ModelSecurity
{
    private ModelSecurity()
    {
        // Used by Entity Framework Core.
    }

    internal ModelSecurity(int securityId, AllocationPercentage allocation)
    {
        SecurityId = securityId;
        Allocation = allocation;
    }

    public int InvestmentModelId { get; private set; }
    public int SecurityId { get; private set; }
    public AllocationPercentage Allocation { get; private set; }
}
