namespace DonutCalculatorApp.Shared.Models;

public sealed class ProductionItem : BaseEntity
{
    public Guid ProductionId { get; set; }

    public Guid MaterialId { get; set; }

    public decimal QuantityUsed { get; set; }
}
