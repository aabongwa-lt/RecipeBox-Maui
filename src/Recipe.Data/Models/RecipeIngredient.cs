using Core.Enums;

namespace Core.Models;

public class RecipeIngredient
{
    public Guid Id;
    public Guid RecipeId {get; set;} = Guid.Empty;
    public Guid IngredientId {get; set;} = Guid.Empty;
    public decimal Quantity {get; set;} = 0;
    public FoodUnit Unit { get; set;}
    public string? Note {get; set;} = String.Empty;
}