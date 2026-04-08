using DonutCalculatorApp.Shared.Enums;

namespace DonutCalculatorApp.Shared.DTOs;

public sealed class PosTransactionDto
{
    public Guid Id { get; set; }

    public DateTime TransactionDate { get; set; }

    public int ItemCount { get; set; }

    public decimal TotalAmount { get; set; }

    public PaymentMethod PaymentMethod { get; set; }
}
