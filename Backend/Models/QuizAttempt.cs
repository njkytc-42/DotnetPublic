using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models;

public class QuizAttempt
{
    [Key]
    public int Id { get; set; } // Changed from string to int

    public required int UserId { get; set; } // Keep as string (likely from JWT)

    public string? UserName { get; set; }

    public string? UserEmail { get; set; }

    // In SQL, this relationship is One-to-Many
    public required List<UserAnswer> Answers { get; set; } = new();

    public int Score { get; set; }
    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public int WrongAnswers { get; set; }
    public double Percentage { get; set; }
    public int TimeTaken { get; set; }
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
}

public class UserAnswer
{
    [Key]
    public int Id { get; set; }

    // Foreign Key to link this answer to the specific QuizAttempt
    public int QuizAttemptId { get; set; }

    // We can't use ObjectId string for relations easily, so we store the question ID as Int
    public required int QuestionId { get; set; }

    public int SelectedAnswer { get; set; }
    public bool IsCorrect { get; set; }
}