using System.ComponentModel.DataAnnotations;

namespace Backend.Models;

public class Question
{
    [Key]
    public int Id { get; set; }

    public required string QuestionText { get; set; }

    public required List<string> Options { get; set; }

    public required int CorrectAnswer { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}