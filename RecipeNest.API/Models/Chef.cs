namespace RecipeNest.API.Models;

public class Chef
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? Biography { get; set; }
    public string? Specialisation { get; set; }
    public string? ProfessionalBackground { get; set; }
    public string? ProfileImageUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property
    public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
}

