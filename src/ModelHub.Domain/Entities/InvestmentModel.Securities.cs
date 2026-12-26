using System;
using System.Collections.Generic;
using System.Linq;
using ModelHub.Domain.Exceptions;
using ModelHub.Domain.Models;
using ModelHub.Domain.ValueObjects;

namespace ModelHub.Domain.Entities;

public sealed partial class InvestmentModel
{
    private readonly List<ModelSecurity> _securities = new();

    public IReadOnlyCollection<ModelSecurity> Securities =>
        _securities.AsReadOnly();

    public ModelSecurity AddSecurity(
        int securityId,
        decimal allocationPercentage,
        int userId)
    {
        EnsureActive();

        if (Status != ModelStatus.Draft)
        {
            throw new BusinessRuleException(
                $"Cannot add securities to a {Status} model. Only Draft models can be edited.");
        }

        if (securityId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(securityId));
        }

        if (userId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(userId));
        }

        var allocation = AllocationPercentage.Create(allocationPercentage);

        if (_securities.Any(item => item.SecurityId == securityId))
        {
            throw new BusinessRuleException(
                "This security is already in the model.");
        }

        var currentTotal = _securities.Sum(item => item.Allocation.Value);

        if (currentTotal + allocation.Value > 100m)
        {
            throw new BusinessRuleException(
                $"Total allocation cannot exceed 100 percent. Current total: {currentTotal}%.");
        }

        var modelSecurity = new ModelSecurity(securityId, allocation);
        _securities.Add(modelSecurity);

        LastMaintainedByUserId = userId;
        var now = DateTime.UtcNow;
        UpdatedUtc = now > UpdatedUtc ? now : UpdatedUtc.AddTicks(1);

        return modelSecurity;
    }
}
