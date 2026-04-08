namespace DonutCalculatorApp.Client.Features.Production.State;

public sealed class ProductionState
{
    public DateTime? SelectedProductionDate { get; private set; }

    public void SetSelectedProductionDate(DateTime? productionDate)
    {
        SelectedProductionDate = productionDate;
    }
}
