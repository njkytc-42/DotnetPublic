using Backend.Data;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class SeedService
{
    private readonly QuizDbContext _context;

    public SeedService(QuizDbContext context)
    {
        _context = context;
    }

    public async Task SeedDataAsync()
    {
        await SeedAdminUserAsync();
        await SeedQuestionsAsync();
    }

    private async Task SeedAdminUserAsync()
    {
        var existingAdmin = await _context.Users
            .FirstOrDefaultAsync(u => u.Role == "admin");

        if (existingAdmin == null)
        {
            var admin = new User
            {
                Email = "admin@quiz.com",
                Password = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Name = "Admin",
                Role = "admin"
            };
            _context.Users.Add(admin);
            await _context.SaveChangesAsync();
        }
    }

    private async Task SeedQuestionsAsync()
    {
        if (!await _context.Questions.AnyAsync())
        {
            var questions = new List<Question>
            {
                new() { QuestionText = "What does HTML stand for?", Options = new List<string> { "Hyper Text Markup Language", "High Tech Modern Language", "Hyper Transfer Markup Language", "Home Tool Markup Language" }, CorrectAnswer = 0 },
                new() { QuestionText = "Which programming language is known as the 'language of the web'?", Options = new List<string> { "Python", "Java", "JavaScript", "C++" }, CorrectAnswer = 2 },
                new() { QuestionText = "What does CSS stand for?", Options = new List<string> { "Computer Style Sheets", "Cascading Style Sheets", "Creative Style System", "Colorful Style Sheets" }, CorrectAnswer = 1 },
                new() { QuestionText = "Which company developed the C# programming language?", Options = new List<string> { "Google", "Apple", "Microsoft", "Oracle" }, CorrectAnswer = 2 },
                new() { QuestionText = "What is the correct file extension for Python files?", Options = new List<string> { ".python", ".pt", ".pyt", ".py" }, CorrectAnswer = 3 },
                new() { QuestionText = "Which of the following is NOT a JavaScript framework?", Options = new List<string> { "React", "Angular", "Django", "Vue" }, CorrectAnswer = 2 },
                new() { QuestionText = "What does API stand for?", Options = new List<string> { "Application Programming Interface", "Advanced Programming Integration", "Application Process Integration", "Advanced Process Interface" }, CorrectAnswer = 0 },
                new() { QuestionText = "Which database is known as a NoSQL database?", Options = new List<string> { "MySQL", "PostgreSQL", "MongoDB", "Oracle" }, CorrectAnswer = 2 },
                new() { QuestionText = "What is the primary purpose of Git?", Options = new List<string> { "Database management", "Version control", "Web hosting", "Code compilation" }, CorrectAnswer = 1 },
                new() { QuestionText = "Which protocol is used for secure communication over the internet?", Options = new List<string> { "HTTP", "FTP", "HTTPS", "SMTP" }, CorrectAnswer = 2 },
                new() { QuestionText = "What does SQL stand for?", Options = new List<string> { "Structured Query Language", "Simple Query Language", "Standard Query Logic", "System Query Language" }, CorrectAnswer = 0 },
                new() { QuestionText = "Which of the following is a backend programming language?", Options = new List<string> { "HTML", "CSS", "Node.js", "Bootstrap" }, CorrectAnswer = 2 },
                new() { QuestionText = "What is the default port number for HTTP?", Options = new List<string> { "443", "8080", "80", "21" }, CorrectAnswer = 2 },
                new() { QuestionText = "Which company developed React?", Options = new List<string> { "Google", "Facebook (Meta)", "Microsoft", "Twitter" }, CorrectAnswer = 1 },
                new() { QuestionText = "What is the purpose of a package manager like npm?", Options = new List<string> { "To compile code", "To manage dependencies", "To host websites", "To debug applications" }, CorrectAnswer = 1 },
                new() { QuestionText = "Which data structure follows LIFO (Last In First Out)?", Options = new List<string> { "Queue", "Array", "Stack", "Linked List" }, CorrectAnswer = 2 },
                new() { QuestionText = "What is Docker primarily used for?", Options = new List<string> { "Version control", "Containerization", "Database management", "Code editing" }, CorrectAnswer = 1 },
                new() { QuestionText = "Which HTTP method is used to update existing data?", Options = new List<string> { "GET", "POST", "PUT", "DELETE" }, CorrectAnswer = 2 },
                new() { QuestionText = "What is the purpose of JWT in web applications?", Options = new List<string> { "Styling web pages", "Authentication and authorization", "Database queries", "File uploads" }, CorrectAnswer = 1 },
                new() { QuestionText = "Which of the following is a cloud computing platform?", Options = new List<string> { "Visual Studio Code", "AWS", "Git", "Linux" }, CorrectAnswer = 1 }
            };

            _context.Questions.AddRange(questions);
            await _context.SaveChangesAsync();
        }
    }
}