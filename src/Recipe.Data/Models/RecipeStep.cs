namespace Core.Models;

public class RecipeStep
{
    public Guid Id;
    public int StepNumber {get; set;}
    public Guid RecipeId {get; set;}
}