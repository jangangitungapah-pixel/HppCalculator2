namespace DonutCalculatorApp.Shared.Models;

public sealed class Inventory : BaseEntity
{
    public Guid MaterialId { get; set; }

    public decimal CurrentStock { get; set; }

    public decimal MinimumStock { get; set; }

    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}
