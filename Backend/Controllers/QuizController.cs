using System.Security.Claims;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class QuizController : ControllerBase
{
    private readonly QuizDbContext _context;

    public QuizController(QuizDbContext context)
    {
        _context = context;
    }

    [HttpGet("questions")]
    public async Task<ActionResult<List<Question>>> GetQuizQuestions()
    {
        // Get random questions for the user
        return await _context.Questions
            .OrderBy(r => Guid.NewGuid())
            .Take(10)
            .ToListAsync();
    }

    [HttpPost("submit")]
    public async Task<ActionResult<QuizResultDto>> SubmitQuiz([FromBody] SubmitQuizDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var questionIds = dto.Answers.Select(a => int.Parse(a.QuestionId)).ToList();

        var questions = await _context.Questions
            .Where(q => questionIds.Contains(q.Id))
            .ToListAsync();

        int correctCount = 0;
        var answerResults = new List<AnswerResultDto>();

        foreach (var answerDto in dto.Answers)
        {
            var qId = int.Parse(answerDto.QuestionId);
            var question = questions.FirstOrDefault(q => q.Id == qId);
            if (question == null) continue;

            bool isCorrect = question.CorrectAnswer == answerDto.SelectedAnswer;
            if (isCorrect) correctCount++;

            answerResults.Add(new AnswerResultDto
            {
                QuestionId = qId.ToString(),
                QuestionText = question.QuestionText,
                Options = question.Options,
                CorrectAnswer = question.CorrectAnswer,
                SelectedAnswer = answerDto.SelectedAnswer,
                IsCorrect = isCorrect
            });
        }

        var attempt = new QuizAttempt
        {
            UserId = userId,
            TotalQuestions = questions.Count,
            CorrectAnswers = correctCount,
            WrongAnswers = questions.Count - correctCount,
            Score = correctCount,
            Percentage = (double)correctCount / questions.Count * 100,
            TimeTaken = dto.TimeTaken,
            CompletedAt = DateTime.UtcNow,
            Answers = dto.Answers.Select(a => new UserAnswer
            {
                QuestionId = int.Parse(a.QuestionId),
                SelectedAnswer = a.SelectedAnswer
            }).ToList()
        };

        _context.QuizAttempts.Add(attempt);
        await _context.SaveChangesAsync();

        return Ok(new QuizResultDto
        {
            Id = attempt.Id.ToString(),
            Score = attempt.Score,
            TotalQuestions = attempt.TotalQuestions,
            CorrectAnswers = attempt.CorrectAnswers,
            WrongAnswers = attempt.WrongAnswers,
            Percentage = attempt.Percentage,
            TimeTaken = attempt.TimeTaken,
            CompletedAt = attempt.CompletedAt,
            AnswerResults = answerResults
        });
    }
}