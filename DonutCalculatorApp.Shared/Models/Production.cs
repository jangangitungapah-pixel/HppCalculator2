using DonutCalculatorApp.Shared.Enums;

namespace DonutCalculatorApp.Shared.Models;

public sealed class Production : BaseEntity
{
    public Guid RecipeId { get; set; }

    public decimal Quantity { get; set; }

    public DateTime ProductionDate { get; set; } = DateTime.UtcNow;

    public ProductionStatus Status { get; set; } = ProductionStatus.Draft;

    public string Notes { get; set; } = string.Empty;
}
