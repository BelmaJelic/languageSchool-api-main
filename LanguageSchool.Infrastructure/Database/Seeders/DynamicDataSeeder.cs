using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using LanguageSchool.Domain.Entities.Identity;
using LanguageSchool.Domain.Entities.Courses;
using LanguageSchool.Domain.Entities.Exams;

namespace LanguageSchool.Infrastructure.Database.Seeders;

/// <summary>
/// Dynamic seeder koji se pokreće u runtime-u,
/// obično pri startu aplikacije (npr. u Program.cs).
/// Koristi se za unos demo/test podataka koji nisu dio migracije.
/// </summary>
public static class DynamicDataSeeder
{
    public static async Task SeedAsync(DatabaseContext context)
    {
        // Osiguraj da baza postoji (bez migracija)
        await context.Database.EnsureCreatedAsync();

        await SeedUsersAsync(context);
        await SeedCategoriesAsync(context);
        await SeedCoursesAsync(context);
        await SeedExamsAsync(context);
    }

    /// <summary>
    /// Kreira demo korisnike ako ih još nema u bazi.
    /// </summary>
    private static async Task SeedUsersAsync(DatabaseContext context)
    {
        if (await context.Users.AnyAsync())
            return;

        var hasher = new PasswordHasher<LanguageSchoolUserEntity>();

        var admin = new LanguageSchoolUserEntity
        {
            Firstname = "Edin",
            Lastname = "Šabić",
            Email = "admin@languageschool.local",
            PasswordHash = hasher.HashPassword(null!, "Admin123!"),
            IsAdmin = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var manager = new LanguageSchoolUserEntity
        {
            Firstname = "Lejla",
            Lastname = "Begić",
            Email = "manager@languageschool.local",
            PasswordHash = hasher.HashPassword(null!, "Manager123!"),
            IsManager = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var employee = new LanguageSchoolUserEntity
        {
            Firstname = "Amna",
            Lastname = "Hadžić",
            Email = "employee@languageschool.local",
            PasswordHash = hasher.HashPassword(null!, "Employee123!"),
            IsEmployee = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var student = new LanguageSchoolUserEntity
        {
            Firstname = "Belma",
            Lastname = "Jelić",
            Email = "student@languageschool.local",
            PasswordHash = hasher.HashPassword(null!, "Student123!"),
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        context.Users.AddRange(
            admin,
            manager,
            employee,
            student
        );

        await context.SaveChangesAsync();
        Console.WriteLine("✅ Dynamic seed: demo users added.");
    }

    /// <summary>
    /// Kreira kategorije kurseva ako ih nema u bazi.
    /// </summary>
    private static async Task SeedCategoriesAsync(DatabaseContext context)
    {
        if (await context.CourseCategories.AnyAsync())
            return;

        var categories = new List<CourseCategoryEntity>
        {
            new() { Name = "Engleski", IsEnabled = true, CreatedAtUtc = DateTime.UtcNow },
            new() { Name = "Njemački", IsEnabled = true, CreatedAtUtc = DateTime.UtcNow },
            new() { Name = "Španski", IsEnabled = true, CreatedAtUtc = DateTime.UtcNow },
            new() { Name = "Francuski", IsEnabled = true, CreatedAtUtc = DateTime.UtcNow },
            new() { Name = "Italijanski", IsEnabled = true, CreatedAtUtc = DateTime.UtcNow },
            new() { Name = "Arapski", IsEnabled = true, CreatedAtUtc = DateTime.UtcNow }
        };

        context.CourseCategories.AddRange(categories);
        await context.SaveChangesAsync();
        Console.WriteLine("✅ Dynamic seed: course categories added.");
    }

    /// <summary>
    /// Kreira demo kurseve ako ih nema u bazi.
    /// </summary>
    private static async Task SeedCoursesAsync(DatabaseContext context)
    {
        if (await context.Courses.AnyAsync())
            return;

        // Get category IDs
        var engleski = await context.CourseCategories.FirstOrDefaultAsync(c => c.Name == "Engleski");
        var njemacki = await context.CourseCategories.FirstOrDefaultAsync(c => c.Name == "Njemački");
        var spanski = await context.CourseCategories.FirstOrDefaultAsync(c => c.Name == "Španski");
        var francuski = await context.CourseCategories.FirstOrDefaultAsync(c => c.Name == "Francuski");

        var courses = new List<CourseEntity>
        {
            new()
            {
                Name = "Engleski - Konverzacija B1",
                CourseDate = DateTime.UtcNow.AddDays(14),
                CourseType = "Online",
                NumberOfClasses = 24,
                DurationInHours = 12,
                ProfessorName = "M. Hadžić",
                CategoryId = engleski?.Id,
                CreatedAtUtc = DateTime.UtcNow
            },
            new()
            {
                Name = "Njemački za početnike A1",
                CourseDate = DateTime.UtcNow.AddDays(7),
                CourseType = "Uživo",
                NumberOfClasses = 32,
                DurationInHours = 16,
                ProfessorName = "L. Begić",
                CategoryId = njemacki?.Id,
                CreatedAtUtc = DateTime.UtcNow
            },
            new()
            {
                Name = "Španski intenzivni A2",
                CourseDate = DateTime.UtcNow.AddDays(21),
                CourseType = "Hybrid",
                NumberOfClasses = 16,
                DurationInHours = 8,
                ProfessorName = "J. Ramírez",
                CategoryId = spanski?.Id,
                CreatedAtUtc = DateTime.UtcNow
            },
            new()
            {
                Name = "Francuski poslovni",
                CourseDate = DateTime.UtcNow.AddDays(30),
                CourseType = "Online",
                NumberOfClasses = 20,
                DurationInHours = 10,
                ProfessorName = "A. Dubois",
                CategoryId = francuski?.Id,
                CreatedAtUtc = DateTime.UtcNow
            },
            new()
            {
                Name = "Engleski FCE priprema",
                CourseDate = DateTime.UtcNow.AddDays(45),
                CourseType = "Uživo",
                NumberOfClasses = 28,
                DurationInHours = 14,
                ProfessorName = "S. Kovač",
                CategoryId = engleski?.Id,
                CreatedAtUtc = DateTime.UtcNow
            },
            new()
            {
                Name = "Njemački B2 napredni",
                CourseDate = DateTime.UtcNow.AddDays(10),
                CourseType = "Online",
                NumberOfClasses = 32,
                DurationInHours = 16,
                ProfessorName = "L. Begić",
                CategoryId = njemacki?.Id,
                CreatedAtUtc = DateTime.UtcNow
            }
        };

        context.Courses.AddRange(courses);
        await context.SaveChangesAsync();
        Console.WriteLine("✅ Dynamic seed: demo courses added.");
    }

    /// <summary>
    /// Kreira demo ispite ako ih nema u bazi.
    /// </summary>
    private static async Task SeedExamsAsync(DatabaseContext context)
    {
        if (await context.Exams.AnyAsync())
            return;

        // Get courses for linking exams
        var courses = await context.Courses.ToListAsync();
        if (!courses.Any())
            return;

        var exams = new List<ExamEntity>();

        foreach (var course in courses)
        {
            // Add 2 exams per course: midterm and final
            exams.Add(new ExamEntity
            {
                Name = $"{course.Name} - Parcijalni ispit",
                ExamDate = DateTime.UtcNow.AddDays(30),
                CourseId = course.Id,
                CreatedAtUtc = DateTime.UtcNow
            });

            exams.Add(new ExamEntity
            {
                Name = $"{course.Name} - Završni ispit",
                ExamDate = DateTime.UtcNow.AddDays(60),
                CourseId = course.Id,
                CreatedAtUtc = DateTime.UtcNow
            });
        }

        context.Exams.AddRange(exams);
        await context.SaveChangesAsync();
        Console.WriteLine("✅ Dynamic seed: demo exams added.");
    }
}
