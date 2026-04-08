namespace DonutCalculatorApp.Shared.DTOs;

public sealed class MaterialDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Unit { get; set; } = string.Empty;

    public decimal PricePerUnit { get; set; }

    public string Category { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
