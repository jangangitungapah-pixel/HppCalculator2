namespace DonutCalculatorApp.Client.Features.Finance.Services;

public sealed class FinanceService
{
    public decimal ApplySignedAmount(decimal amount, bool isExpense)
    {
        return isExpense ? amount * -1m : amount;
    }
}
