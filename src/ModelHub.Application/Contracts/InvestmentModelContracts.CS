using System;
using System.ComponentModel.DataAnnotations;
using ModelHub.Domain.Models;

namespace ModelHub.Application.Contracts;

public sealed class CreateInvestmentModelRequest
{
    // Used when ASP.NET Core reads the Swagger JSON.
    public CreateInvestmentModelRequest()
    {
    }

    // Keeps existing code and tests that call the three-argument constructor.
    public CreateInvestmentModelRequest(
        string Name,
        string? Description,
        string RiskLevel)
    {
        this.Name = Name;
        this.Description = Description;
        this.RiskLevel = RiskLevel;
    }

    [Required(ErrorMessage = "Model name is required.")]
    [StringLength(
        200,
        ErrorMessage = "Model name cannot exceed 200 characters.")]
    public string Name { get; init; } = string.Empty;

    [StringLength(
        4000,
        ErrorMessage = "Description cannot exceed 4000 characters.")]
    public string? Description { get; init; }

    [Required(ErrorMessage = "Risk level is required.")]
    [RegularExpression(
        "^(Low|Medium|High)$",
        ErrorMessage = "Risk level must be Low, Medium, or High.")]
    public string RiskLevel { get; init; } = string.Empty;
}

public sealed record UpdateInvestmentModelRequest(
    string Name,
    string? Description);

public sealed record InvestmentModelResponse(
    int Id,
    string Name,
    string? Description,
    ModelStatus Status,
    int CreatedByUserId);

public sealed record CreatedInvestmentModelResponse(
    int Id,
    string Name,
    string? Description,
    string RiskLevel,
    string Status,
    bool IsActive,
    int CreatedByUserId,
    DateTime CreatedUtc,
    DateTime UpdatedUtc);
