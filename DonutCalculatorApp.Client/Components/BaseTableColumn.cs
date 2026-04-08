using Microsoft.AspNetCore.Components;

namespace DonutCalculatorApp.Client.Components;

public sealed class BaseTableColumn<TItem>
{
    public string Title { get; set; } = string.Empty;

    public RenderFragment<TItem> CellTemplate { get; set; } = _ => builder => { };

    public Func<TItem, object>? SortBy { get; set; }

    public Func<TItem, string?>? SearchTextSelector { get; set; }
}
