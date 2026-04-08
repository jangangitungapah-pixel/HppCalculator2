namespace DonutCalculatorApp.Shared.Models;

public sealed class Recipe : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal OutputQuantity { get; set; }

    public string OutputUnit { get; set; } = string.Empty;

    public List<RecipeItem> Items { get; set; } = [];

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
