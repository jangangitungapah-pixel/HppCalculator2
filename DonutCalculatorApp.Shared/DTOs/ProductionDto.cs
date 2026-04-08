using DonutCalculatorApp.Shared.Enums;

namespace DonutCalculatorApp.Shared.DTOs;

public sealed class ProductionDto
{
    public Guid Id { get; set; }

    public Guid RecipeId { get; set; }

    public string RecipeName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public DateTime ProductionDate { get; set; }

    public ProductionStatus Status { get; set; }
}
