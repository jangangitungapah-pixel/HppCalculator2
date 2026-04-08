namespace DonutCalculatorApp.Client.Components;

public sealed class SelectOption<TValue>
{
    public string Text { get; set; } = string.Empty;

    public TValue? Value { get; set; }
}
