namespace RecipeNest.API.Models;

public class Recipe
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Ingredients { get; set; } = string.Empty; // JSON or delimited string
    public string Instructions { get; set; } = string.Empty;
    public int PreparationTime { get; set; } // in minutes
    public int CookingTime { get; set; } // in minutes
    public string DifficultyLevel { get; set; } = string.Empty; // Easy, Medium, Hard
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Foreign key
    public int ChefId { get; set; }

    // Navigation property
    public Chef Chef { get; set; } = null!;
}

