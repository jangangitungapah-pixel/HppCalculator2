namespace DonutCalculatorApp.Client.Features.MaterialCatalog.Services;

public sealed class MaterialCatalogService
{
    public List<string> GetDefaultCategories()
    {
        return ["Dry Goods", "Dairy", "Packaging", "Beverage", "Fresh Produce"];
    }
}
