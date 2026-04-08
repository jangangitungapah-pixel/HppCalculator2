namespace DonutCalculatorApp.Shared.Models;

public sealed class PosTransactionItem : BaseEntity
{
    public Guid TransactionId { get; set; }

    public Guid RecipeId { get; set; }

    public decimal Quantity { get; set; }

    public decimal Price { get; set; }

    public decimal Subtotal { get; set; }
}
