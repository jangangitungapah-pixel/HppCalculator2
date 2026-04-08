namespace DonutCalculatorApp.Shared.Models;

public sealed class RecipeItem : BaseEntity
{
    public Guid RecipeId { get; set; }

    public Guid MaterialId { get; set; }

    public decimal Quantity { get; set; }

    public string Unit { get; set; } = string.Empty;
}
