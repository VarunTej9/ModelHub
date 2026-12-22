using System;

namespace ModelHub.Domain.Entities;

public sealed class Security
{
    private Security()
    {
        // Used by Entity Framework Core.
    }

    public Security(string identifier, string name, bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(identifier) || identifier.Trim().Length > 50)
        {
            throw new ArgumentException(
                "A security identifier of up to 50 characters is required.",
                nameof(identifier));
        }

        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 200)
        {
            throw new ArgumentException(
                "A security name of up to 200 characters is required.",
                nameof(name));
        }

        Identifier = identifier.Trim();
        Name = name.Trim();
        IsActive = isActive;
    }

    public int Id { get; private set; }
    public string Identifier { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
}
