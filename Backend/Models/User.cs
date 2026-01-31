using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Backend.Models;

public class User
{
    [Key]
    public int Id { get; set; } // Changed from string to int

    public required string Email { get; set; }

    [JsonIgnore] // Prevents password from being sent back to frontend
    public required string Password { get; set; }

    public required string Name { get; set; }

    public string Role { get; set; } = "user";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}