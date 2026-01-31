using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "admin")]
public class AdminController : ControllerBase
{
    private readonly QuizDbContext _context;

    public AdminController(QuizDbContext context)
    {
        _context = context;
    }

    [HttpGet("reports")]
    public async Task<ActionResult<List<QuizAttempt>>> GetAllReports()
    {
        return await _context.QuizAttempts.Include(a => a.Answers).OrderByDescending(a => a.CompletedAt).ToListAsync();
    }

    [HttpGet("stats")]
    public async Task<ActionResult<StatsDto>> GetStats()
    {
        var totalUsers = await _context.Users.CountAsync(u => u.Role == "user");
        var totalQuestions = await _context.Questions.CountAsync();
        var totalAttempts = await _context.QuizAttempts.CountAsync();
        var attempts = await _context.QuizAttempts.ToListAsync();
        var averageScore = attempts.Any() ? Math.Round(attempts.Average(a => a.Percentage), 2) : 0;

        return Ok(new StatsDto { TotalUsers = totalUsers, TotalQuestions = totalQuestions, TotalAttempts = totalAttempts, AverageScore = averageScore });
    }

    [HttpGet("users")]
    public async Task<ActionResult> GetUsers()
    {
        var users = await _context.Users.Where(u => u.Role == "user")
            .Select(u => new { Id = u.Id.ToString(), u.Email, u.Name, u.CreatedAt }).ToListAsync();
        return Ok(users);
    }
}