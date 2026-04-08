using DonutCalculatorApp.Shared.Enums;

namespace DonutCalculatorApp.Shared.Models;

public sealed class PosTransaction : BaseEntity
{
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    public List<PosTransactionItem> Items { get; set; } = [];

    public decimal TotalAmount { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public string Notes { get; set; } = string.Empty;
}
