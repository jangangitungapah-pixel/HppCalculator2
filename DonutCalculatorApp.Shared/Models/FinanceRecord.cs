using DonutCalculatorApp.Shared.Enums;

namespace DonutCalculatorApp.Shared.Models;

public sealed class FinanceRecord : BaseEntity
{
    public DateTime Date { get; set; } = DateTime.UtcNow;

    public decimal Amount { get; set; }

    public FinanceType Type { get; set; }

    public string Source { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
