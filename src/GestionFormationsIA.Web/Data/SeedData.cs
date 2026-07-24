using GestionFormationsIA.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GestionFormationsIA.Web.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        if (db.Database.IsSqlite()) await db.Database.EnsureCreatedAsync();
        else if (db.Database.IsRelational()) await db.Database.MigrateAsync();
        else await db.Database.EnsureCreatedAsync();
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Administrateur", "Formateur", "Apprenant" })
            if (!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole(role));

        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        await EnsureUserAsync(users, "admin@test.local", "Admin123!", "Administrateur", "Admin Test");
        await EnsureUserAsync(users, "apprenant@test.local", "Test123!", "Apprenant", "Apprenant Test");
        await EnsureUserAsync(users, "formateur@test.local", "Test123!", "Formateur", "Formateur Test 1");

        var obsoleteAdmin = await users.FindByEmailAsync("admin@" + "gestionformations.local");
        if (obsoleteAdmin is not null) await users.DeleteAsync(obsoleteAdmin);

        var categories = await db.Categories.OrderBy(c => c.Id).ToListAsync();
        if (categories.Count == 0)
        {
            categories =
            [
                new Category { Name = "Intelligence artificielle", Description = "Fondamentaux et usages de l’IA." },
                new Category { Name = "Développement web", Description = "Applications web modernes et sécurisées." },
                new Category { Name = "Data", Description = "Analyse, visualisation et exploitation des données." }
            ];
            db.AddRange(categories);
            await db.SaveChangesAsync();
        }

        var trainers = new List<Trainer>();
        for (var index = 1; index <= 3; index++)
        {
            var trainer = await db.Trainers.FirstOrDefaultAsync(t => t.FirstName == "Formateur Test" && t.LastName == index.ToString())
                ?? await db.Trainers.FindAsync(index);
            if (trainer is null)
            {
                trainer = new Trainer();
                db.Add(trainer);
            }
            trainer.FirstName = "Formateur Test";
            trainer.LastName = index.ToString();
            trainer.Email = "formateur@test.local";
            trainer.Specialty = index switch { 1 => "Intelligence artificielle", 2 => "Développement web", _ => "Données et visualisation" };
            trainer.Biography = $"Profil fictif de démonstration du formateur Test {index}.";
            trainers.Add(trainer);
        }
        await db.SaveChangesAsync();

        if (await db.Formations.AnyAsync())
        {
            await EnsureDemoEnrollmentAsync(db, users);
            return;
        }
        var formations = new[]
        {
            new Formation { Title = "Découvrir l’IA générative", Description = "Comprendre les modèles génératifs et créer un premier cas d’usage.", DurationHours = 8, Level = "Débutant", CategoryId = categories[0].Id, TrainerId = trainers[0].Id },
            new Formation { Title = "ASP.NET Core MVC pratique", Description = "Construire une application MVC avec Entity Framework Core.", DurationHours = 18, Level = "Intermédiaire", CategoryId = categories[1].Id, TrainerId = trainers[1].Id },
            new Formation { Title = "Data visualisation essentielle", Description = "Transformer les données en tableaux de bord lisibles.", DurationHours = 10, Level = "Débutant", CategoryId = categories[2].Id, TrainerId = trainers[1].Id }
        };
        db.AddRange(formations); await db.SaveChangesAsync();
        var modules = new[]
        {
            new CourseModule { Title = "Comprendre l’IA", Description = "Notions clés, modèles et limites.", Order = 1, DurationMinutes = 90, FormationId = formations[0].Id },
            new CourseModule { Title = "Créer de bons prompts", Description = "Méthode et exemples de prompting.", Order = 2, DurationMinutes = 120, FormationId = formations[0].Id },
            new CourseModule { Title = "MVC et routage", Description = "Contrôleurs, vues et routes.", Order = 1, DurationMinutes = 150, FormationId = formations[1].Id },
            new CourseModule { Title = "Entity Framework Core", Description = "Modèles, DbContext et migrations.", Order = 2, DurationMinutes = 180, FormationId = formations[1].Id },
            new CourseModule { Title = "Choisir le bon graphique", Description = "Principes de visualisation.", Order = 1, DurationMinutes = 120, FormationId = formations[2].Id }
        };
        db.AddRange(modules); await db.SaveChangesAsync();
        var course = new LessonContent { Title = "Qu’est-ce qu’un modèle génératif ?", Description = "Cours d’introduction", Content = "Un modèle génératif apprend des structures dans des données afin de produire de nouveaux contenus. Il faut toujours vérifier ses résultats.", Type = LessonContentType.Cours, ModuleId = modules[0].Id };
        var quiz = new LessonContent { Title = "Quiz de validation", Description = "Vérifiez les notions essentielles.", Content = "Choisissez une réponse pour chaque question.", Type = LessonContentType.Quiz, ModuleId = modules[0].Id };
        db.AddRange(course, quiz); await db.SaveChangesAsync();
        var question = new QuizQuestion { QuestionText = "Quel est un bon réflexe face à une réponse produite par une IA ?", LessonContentId = quiz.Id };
        db.Add(question); await db.SaveChangesAsync();
        db.AddRange(
            new QuizAnswer { AnswerText = "La vérifier avec des sources fiables", IsCorrect = true, QuizQuestionId = question.Id },
            new QuizAnswer { AnswerText = "La considérer toujours exacte", IsCorrect = false, QuizQuestionId = question.Id },
            new QuizAnswer { AnswerText = "Ignorer le contexte", IsCorrect = false, QuizQuestionId = question.Id });
        await db.SaveChangesAsync();
        await EnsureDemoEnrollmentAsync(db, users);
    }

    private static async Task EnsureUserAsync(UserManager<ApplicationUser> users, string email, string password, string role, string displayName)
    {
        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await users.CreateAsync(user, password);
            if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }
        if (!await users.IsInRoleAsync(user, role))
        {
            var roleResult = await users.AddToRoleAsync(user, role);
            if (!roleResult.Succeeded) throw new InvalidOperationException(string.Join("; ", roleResult.Errors.Select(e => e.Description)));
        }
        var claims = await users.GetClaimsAsync(user);
        foreach (var existing in claims.Where(c => c.Type == "display_name" && c.Value != displayName))
            await users.RemoveClaimAsync(user, existing);
        if (!claims.Any(c => c.Type == "display_name" && c.Value == displayName))
            await users.AddClaimAsync(user, new Claim("display_name", displayName));
    }

    private static async Task EnsureDemoEnrollmentAsync(ApplicationDbContext db, UserManager<ApplicationUser> users)
    {
        var learner = await users.FindByEmailAsync("apprenant@test.local");
        var formationId = await db.Formations.OrderBy(f => f.Id).Select(f => f.Id).FirstOrDefaultAsync();
        if (learner is not null && formationId != 0 && !await db.Enrollments.AnyAsync(e => e.UserId == learner.Id && e.FormationId == formationId))
        {
            db.Enrollments.Add(new Enrollment { UserId = learner.Id, FormationId = formationId });
            await db.SaveChangesAsync();
        }
    }
}
