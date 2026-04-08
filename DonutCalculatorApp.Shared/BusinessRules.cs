using DonutCalculatorApp.Shared.Models;

namespace DonutCalculatorApp.Shared;

public static class BusinessRules
{
    public static StockValidationResult ValidateStockBeforeProduction(
        Recipe recipe,
        decimal quantity,
        List<Inventory> inventories)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        ArgumentNullException.ThrowIfNull(inventories);

        if (recipe.Items.Count == 0)
        {
            return StockValidationResult.Failure("Recipe harus memiliki minimal satu material.");
        }

        if (recipe.OutputQuantity <= 0)
        {
            return StockValidationResult.Failure("OutputQuantity recipe harus lebih besar dari nol.");
        }

        if (quantity <= 0)
        {
            return StockValidationResult.Failure("Quantity produksi harus lebih besar dari nol.");
        }

        var requiredMaterials = CalculateProductionMaterialUsage(recipe, quantity);

        foreach (var requiredMaterial in requiredMaterials)
        {
            var inventory = inventories.FirstOrDefault(item => item.MaterialId == requiredMaterial.MaterialId);
            if (inventory is null)
            {
                return StockValidationResult.Failure(
                    $"Inventory untuk material '{requiredMaterial.MaterialId}' belum tersedia.");
            }

            if (inventory.CurrentStock < requiredMaterial.RequiredQuantity)
            {
                return StockValidationResult.Failure(
                    $"Stok material '{requiredMaterial.MaterialId}' tidak cukup. Dibutuhkan {requiredMaterial.RequiredQuantity}, tersedia {inventory.CurrentStock}.");
            }
        }

        return StockValidationResult.Success();
    }

    public static decimal CalculateRecipeCost(
        Recipe recipe,
        List<Material> materials)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        ArgumentNullException.ThrowIfNull(materials);

        if (recipe.Items.Count == 0)
        {
            return 0m;
        }

        decimal totalCost = 0m;

        foreach (var recipeItem in recipe.Items)
        {
            var material = materials.FirstOrDefault(item => item.Id == recipeItem.MaterialId);
            if (material is null)
            {
                throw new InvalidOperationException(
                    $"Material dengan id '{recipeItem.MaterialId}' tidak ditemukan.");
            }

            totalCost += recipeItem.Quantity * material.PricePerUnit;
        }

        return totalCost;
    }

    public static List<ProductionMaterialUsage> CalculateProductionMaterialUsage(
        Recipe recipe,
        decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(recipe);

        if (recipe.OutputQuantity <= 0)
        {
            throw new InvalidOperationException("OutputQuantity recipe harus lebih besar dari nol.");
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity produksi harus lebih besar dari nol.");
        }

        var multiplier = quantity / recipe.OutputQuantity;

        return recipe.Items
            .Select(item => new ProductionMaterialUsage
            {
                MaterialId = item.MaterialId,
                Unit = item.Unit,
                RequiredQuantity = item.Quantity * multiplier
            })
            .ToList();
    }
}

public sealed class StockValidationResult
{
    public bool IsValid { get; init; }

    public string ErrorMessage { get; init; } = string.Empty;

    public static StockValidationResult Success()
    {
        return new StockValidationResult
        {
            IsValid = true,
            ErrorMessage = string.Empty
        };
    }

    public static StockValidationResult Failure(string errorMessage)
    {
        return new StockValidationResult
        {
            IsValid = false,
            ErrorMessage = errorMessage
        };
    }
}

public sealed class ProductionMaterialUsage
{
    public Guid MaterialId { get; set; }

    public decimal RequiredQuantity { get; set; }

    public string Unit { get; set; } = string.Empty;
}
