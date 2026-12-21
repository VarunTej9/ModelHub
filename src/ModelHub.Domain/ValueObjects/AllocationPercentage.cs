using System.Collections.Generic;
using ModelHub.Domain.Exceptions;

namespace ModelHub.Domain.ValueObjects;

public readonly record struct AllocationPercentage
{
    private AllocationPercentage(decimal value)
    {
        Value = value;
    }

    public decimal Value { get; }

    public static AllocationPercentage Create(decimal value)
    {
        if (value < 0m || value > 100m)
        {
            throw new ValidationException(
                "Validation failed.",
                new Dictionary<string, string[]>
                {
                    ["AllocationPercentage"] = new[]
                    {
                        "Allocation must be between 0 and 100 percent."
                    }
                });
        }

        return new AllocationPercentage(value);
    }
}
