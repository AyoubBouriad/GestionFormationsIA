using GestionFormationsIA.Web.Data;
using GestionFormationsIA.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionFormationsIA.Web.Controllers;

[Authorize(Roles = "Administrateur")]
public class AdminController(ApplicationDbContext db, UserManager<ApplicationUser> users) : Controller
{
    public async Task<IActionResult> Index()
    {
        var categories = await db.Categories.Include(c => c.Formations).OrderBy(c => c.Name).ToListAsync();
        var formations = await db.Formations.Include(f => f.Enrollments).OrderBy(f => f.Title).ToListAsync();
        var enrollments = await db.Enrollments.Include(e => e.Formation).Include(e => e.User).OrderByDescending(e => e.EnrollmentDate).ToListAsync();

        var monthly = Enumerable.Range(0, 6)
            .Select(offset => new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1).AddMonths(offset - 5))
            .Select(month => new ChartPoint(
                month.ToString("MMM yyyy", System.Globalization.CultureInfo.GetCultureInfo("fr-FR")),
                enrollments.Count(e => e.EnrollmentDate.Year == month.Year && e.EnrollmentDate.Month == month.Month)))
            .ToList();

        var model = new AdminDashboardViewModel
        {
            FormationCount = formations.Count,
            TrainerCount = await db.Trainers.CountAsync(),
            CategoryCount = categories.Count,
            ModuleCount = await db.Modules.CountAsync(),
            LearnerCount = (await users.GetUsersInRoleAsync("Apprenant")).Count,
            EnrollmentCount = enrollments.Count,
            CourseCount = await db.LessonContents.CountAsync(c => c.Type == LessonContentType.Cours),
            ExerciseCount = await db.LessonContents.CountAsync(c => c.Type == LessonContentType.Exercice),
            QuizCount = await db.LessonContents.CountAsync(c => c.Type == LessonContentType.Quiz),
            FormationsByCategory = categories.Select(c => new ChartPoint(c.Name, c.Formations.Count)).ToList(),
            EnrollmentsByFormation = formations.Select(f => new ChartPoint(f.Title, f.Enrollments.Count)).ToList(),
            EnrollmentsByMonth = monthly,
            RecentEnrollments = enrollments.Take(6).ToList()
        };
        return View(model);
    }
}
