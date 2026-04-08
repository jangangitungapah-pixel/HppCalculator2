namespace DonutCalculatorApp.Client.Features.MaterialCatalog.State;

public sealed class MaterialCatalogState
{
    public string SearchKeyword { get; private set; } = string.Empty;

    public void SetSearchKeyword(string? value)
    {
        SearchKeyword = value?.Trim() ?? string.Empty;
    }
}
