namespace DonutCalculatorApp.Client.Features.Inventory.Services;

public sealed class InventoryService
{
    public decimal CalculateStockGap(decimal currentStock, decimal minimumStock)
    {
        return minimumStock - currentStock;
    }
}
