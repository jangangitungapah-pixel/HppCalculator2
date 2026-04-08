namespace DonutCalculatorApp.Client.Features.Inventory.State;

public sealed class InventoryState
{
    public bool ShowOnlyLowStock { get; private set; }

    public void ToggleLowStockFilter()
    {
        ShowOnlyLowStock = !ShowOnlyLowStock;
    }
}
