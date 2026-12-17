using Microsoft.EntityFrameworkCore;
namespace Projektijuhtimine.Application.Data;
public static class SeedData
{
    public static void Generate(ApplicationDbContext db)
    {
        // Seeding is idempotent and intended for an empty development database.
        if (db.Users.Any() || db.Projects.Any() || db.Tasks.Any() ||
            db.ProjectTeam.Any() || db.TimeLogs.Any() || db.Attachments.Any()) return;
        using var transaction = db.Database.BeginTransaction();
        var firstNames = new[] { "Mari", "Karl", "Liis", "Martin", "Kaisa", "Rasmus", "Anna", "Joonas", "Laura", "Markus" };
        var lastNames = new[] { "Tamm", "Saar", "Kask", "Mets", "Kivi", "Pärn", "Sepp", "Rebane" };
        var users = Enumerable.Range(0, 40).Select(i => new User
        {
            Username = firstNames[i % firstNames.Length] + " " + lastNames[(i / firstNames.Length + i) % lastNames.Length],
            Email = $"tootaja{i+1}@example.com",
            Password = "DEMO_ACCOUNT_NO_LOGIN"
        }).ToList();
        db.Users.AddRange(users);
        var projectNames = new[] { "Kodulehe uuendamine", "Mobiilirakenduse arendus", "Andmebaasi korrastamine", "Kliendiportaali loomine", "Veebipoe arendus", "Broneerimissüsteem", "Aruandluse automatiseerimine", "Laohalduse lahendus", "Kasutajaliidese uuendus", "API integratsioon" };
        var projects = Enumerable.Range(0, 40).Select(i => new Project
        {
            Name = projectNames[i % projectNames.Length] + " – " + (2026 + i / 20) + " / " + (i + 1),
            StartDate = new DateTime(2026, 1, 5).AddDays(i * 5),
            Deadline = new DateTime(2026, 1, 5).AddDays(i * 5 + 90),
            Budget = 12000 + (i % 12) * 2500,
            HourlyRate = 45 + (i % 5) * 10
        }).ToList();
        db.Projects.AddRange(projects);
        db.SaveChanges();
        db.ProjectTeam.AddRange(Enumerable.Range(0, 80).Select(i => new ProjectTeam { ProjectId = projects[i % 40].Id, UserId = users[(i + i / 40) % 40].Id }));
        var taskTitles = new[] { "Nõuete analüüs", "Andmemudeli koostamine", "Kasutajaliidese kujundamine", "API arendamine", "Automaattestide kirjutamine", "Turvatestimine", "Dokumentatsiooni koostamine", "Kasutajatestimine", "Veaparandused", "Rakenduse juurutamine" };
        var tasks = Enumerable.Range(0, 80).Select(i => new ProjectTask
        {
            ProjectId = projects[i % 40].Id,
            ResponsibleUserId = users[i % 40].Id,
            Title = taskTitles[i % taskTitles.Length] + " – etapp " + (i / 10 + 1),
            StartDate = projects[i % 40].StartDate.AddDays(5),
            EstimatedHours = 8 + (i % 8) * 4,
            FixedPrice = i % 6 == 0 ? 500 + (i % 4) * 200 : null,
            Description = "Projekti tööetapp: " + taskTitles[i % taskTitles.Length].ToLowerInvariant() + ".",
            IsCompleted = i % 3 == 0
        }).ToList();
        db.Tasks.AddRange(tasks);
        db.SaveChanges();
        db.TimeLogs.AddRange(Enumerable.Range(0, 80).Select(i => new TimeLog
        {
            TaskId = tasks[i].Id, UserId = users[i % 40].Id,
            Date = tasks[i].StartDate.AddDays(i % 7),
            Hours = 2 + (i % 7),
            Description = "Teostatud töö: " + taskTitles[i % taskTitles.Length].ToLowerInvariant()
        }));
        db.Attachments.AddRange(Enumerable.Range(0, 80).Select(i => new Attachment
        {
            TaskId = tasks[i].Id, UserId = users[i % 40].Id,
            FileName = $"projekt_{i+1}_aruanne.pdf",
            FilePath = $"/demo/dokumendid/projekt_{i+1}_aruanne.pdf",
            UploadedAt = tasks[i].StartDate.AddDays(i % 8)
        }));
        db.SaveChanges();
        transaction.Commit();
    }
}
