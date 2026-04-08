namespace DonutCalculatorApp.Client.Features.Dashboard.State;

public sealed class DashboardState
{
    public bool IsInitialized { get; private set; }

    public DateTime LastRefreshedAt { get; private set; } = DateTime.UtcNow;

    public void MarkInitialized()
    {
        IsInitialized = true;
        LastRefreshedAt = DateTime.UtcNow;
    }
}
