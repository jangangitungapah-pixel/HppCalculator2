namespace DonutCalculatorApp.Client.Features.Finance.State;

public sealed class FinanceState
{
    public DateTime ReportDate { get; private set; } = DateTime.Today;

    public void SetReportDate(DateTime reportDate)
    {
        ReportDate = reportDate.Date;
    }
}
