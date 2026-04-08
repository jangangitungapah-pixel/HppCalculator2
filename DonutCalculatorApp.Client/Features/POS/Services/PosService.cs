namespace DonutCalculatorApp.Client.Features.POS.Services;

public sealed class PosService
{
    public decimal CalculateSubtotal(decimal quantity, decimal price)
    {
        return quantity * price;
    }
}
