namespace Core.Models;

public class Recipe
{
    public Guid Id;
    public string Name {get; set;} = String.Empty;
    public string Description {get; set;} = String.Empty;
    public int CookTime {get; set;}
    public Guid Instructions { get; set; }
}