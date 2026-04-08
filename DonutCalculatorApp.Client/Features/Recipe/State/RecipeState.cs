namespace DonutCalculatorApp.Client.Features.Recipe.State;

public sealed class RecipeState
{
    public Guid? SelectedRecipeId { get; private set; }

    public void SetSelectedRecipe(Guid? recipeId)
    {
        SelectedRecipeId = recipeId;
    }
}
