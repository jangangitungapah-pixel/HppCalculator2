using Microsoft.AspNetCore.Components;

namespace DonutCalculatorApp.Client.Components;

public sealed class MultiTabItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public string Title { get; set; } = string.Empty;

    public bool Closable { get; set; } = true;

    public object? State { get; set; }

    public RenderFragment? ChildContent { get; set; }
}
