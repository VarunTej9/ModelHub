using System;
using System.Collections.Generic;
using ModelHub.Domain.Exceptions;
using ModelHub.Domain.Models;
using ModelHub.Domain.ValueObjects;

namespace ModelHub.Domain.Entities;

public sealed partial class InvestmentModel
{
    private InvestmentModel()
    {
        // Used by Entity Framework Core.
    }

    public InvestmentModel(
        string name,
        string? description,
        RiskLevel riskLevel,
        int createdByUserId)
    {
        NameValue = ModelName.Create(name);
        Description = ValidateAndNormalizeDescription(description);

        if (!Enum.IsDefined(riskLevel))
        {
            throw InvalidField(
                nameof(RiskLevel),
                "Risk level must be Low, Medium, or High.");
        }

        if (createdByUserId <= 0)
        {
            throw InvalidField(
                nameof(CreatedByUserId),
                "A valid creator is required.");
        }

        RiskLevel = riskLevel;
        CreatedByUserId = createdByUserId;
        Status = ModelStatus.Draft;
        IsActive = true;
        CreatedUtc = UpdatedUtc = DateTime.UtcNow;
    }

    public int Id { get; private set; }
    public ModelName NameValue { get; private set; } = null!;
    public string Name => NameValue.Value;
    public string? Description { get; private set; }
    public RiskLevel RiskLevel { get; private set; }
    public ModelStatus Status { get; private set; }
    public bool IsActive { get; private set; }
    public int CreatedByUserId { get; private set; }
    public DateTime CreatedUtc { get; private set; }
    public DateTime UpdatedUtc { get; private set; }

    public int? LastMaintainedByUserId { get; private set; }
    public DateTime? DeletedUtc { get; private set; }
    public int? DeletedByUserId { get; private set; }

    public void UpdateDraft(string name, string? description, int userId)
    {
        EnsureActive();

        if (Status == ModelStatus.Rejected)
        {
            throw new BusinessRuleException(
                "Return the rejected model to Draft before updating it.");
        }

        if (Status != ModelStatus.Draft)
        {
            throw new BusinessRuleException(
                $"Cannot update a {Status} model. Only Draft models can be updated.");
        }

        var validatedName = ModelName.Create(name);
        var validatedDescription = ValidateAndNormalizeDescription(description);

        NameValue = validatedName;
        Description = validatedDescription;
        LastMaintainedByUserId = userId;
        UpdatedUtc = DateTime.UtcNow;
    }

    public void ReturnToDraft(int userId)
    {
        EnsureActive();

        if (Status != ModelStatus.Rejected)
        {
            throw new BusinessRuleException(
                "Only Rejected models can be returned to Draft.");
        }

        Status = ModelStatus.Draft;
        LastMaintainedByUserId = userId;
        UpdatedUtc = DateTime.UtcNow;
    }

    public void SoftDelete(int userId)
    {
        EnsureActive();

        if (Status != ModelStatus.Draft)
        {
            throw new BusinessRuleException(
                $"Cannot delete a {Status} model. Only Draft models can be deleted.");
        }

        var now = DateTime.UtcNow;
        IsActive = false;
        DeletedUtc = now;
        DeletedByUserId = userId;
        LastMaintainedByUserId = userId;
        UpdatedUtc = now;
    }

    public void Submit()
    {
        EnsureActive();

        if (Status is not (ModelStatus.Draft or ModelStatus.Rejected))
        {
            throw new BusinessRuleException(
                "Only Draft or Rejected models can be submitted.");
        }

        Status = ModelStatus.Submitted;
        UpdatedUtc = DateTime.UtcNow;
    }

    public void Approve() => Review(ModelStatus.Approved);

    public void Reject() => Review(ModelStatus.Rejected);

    private void Review(ModelStatus nextStatus)
    {
        EnsureActive();

        if (Status != ModelStatus.Submitted)
        {
            throw new BusinessRuleException(
                "Only Submitted models can be reviewed.");
        }

        Status = nextStatus;
        UpdatedUtc = DateTime.UtcNow;
    }

    private void EnsureActive()
    {
        if (!IsActive)
        {
            throw new BusinessRuleException(
                "A deleted model cannot be changed.");
        }
    }

    private static string? ValidateAndNormalizeDescription(string? description)
    {
        if (description is not null && description.Length > 4000)
        {
            throw InvalidField(
                nameof(Description),
                "Description cannot exceed 4000 characters.");
        }

        return string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    private static ValidationException InvalidField(string field, string message) =>
        new(
            "Validation failed.",
            new Dictionary<string, string[]> { [field] = new[] { message } });
}
