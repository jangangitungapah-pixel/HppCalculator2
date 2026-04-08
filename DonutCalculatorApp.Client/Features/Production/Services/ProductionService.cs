namespace DonutCalculatorApp.Client.Features.Production.Services;

public sealed class ProductionService
{
    public string DescribeLifecycle()
    {
        return "Siklus produksi berjalan dari draft, in progress, completed, hingga cancelled.";
    }
}
