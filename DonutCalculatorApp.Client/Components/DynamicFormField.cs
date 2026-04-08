namespace DonutCalculatorApp.Client.Components;

public sealed class DynamicFormField
{
    public string Key { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;

    public string Placeholder { get; set; } = string.Empty;

    public string HelperText { get; set; } = string.Empty;

    public DynamicFormFieldType FieldType { get; set; } = DynamicFormFieldType.Text;

    public string Value { get; set; } = string.Empty;

    public bool Required { get; set; }

    public int Lines { get; set; } = 1;

    public IReadOnlyCollection<SelectOption<string>> Options { get; set; } = Array.Empty<SelectOption<string>>();
}

public enum DynamicFormFieldType
{
    Text = 0,
    Multiline = 1,
    Number = 2,
    Select = 3
}
