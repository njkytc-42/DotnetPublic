using Backend.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Backend.Data;

public class QuizDbContext : DbContext
{
    public QuizDbContext(DbContextOptions<QuizDbContext> options) : base(options) { }

    public DbSet<Question> Questions { get; set; }
    public DbSet<QuizAttempt> QuizAttempts { get; set; }
    public DbSet<UserAnswer> UserAnswers { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 1. Handle the List<string> Options in Question
        // SQL can't store a "List" in one cell by default. 
        // We will tell it to convert the list to a JSON string when saving, and back to a list when reading.

        // for mysql
        //modelBuilder.Entity<Question>()
          //  .Property(q => q.Options)
           // .HasConversion(
              //  v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
            //    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>()
          //  );

        //for sqlite
        modelBuilder.Entity<Question>()
        .Property(q => q.Options)
        .HasConversion(
            v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null),
            v => System.Text.Json.JsonSerializer.Deserialize<List<string>>(v, (System.Text.Json.JsonSerializerOptions?)null) ?? new List<string>()
        );

        // 2. Configure the relationship between QuizAttempt and UserAnswer
        modelBuilder.Entity<QuizAttempt>()
            .HasMany(q => q.Answers)
            .WithOne()
            .HasForeignKey(a => a.QuizAttemptId)
            .OnDelete(DeleteBehavior.Cascade); // If we delete an attempt, delete its answers
    }
}