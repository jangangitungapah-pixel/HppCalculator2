namespace DonutCalculatorApp.Shared.DTOs;

public sealed class RecipeDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal OutputQuantity { get; set; }

    public string OutputUnit { get; set; } = string.Empty;

    public int ItemCount { get; set; }

    public decimal EstimatedCost { get; set; }
}
