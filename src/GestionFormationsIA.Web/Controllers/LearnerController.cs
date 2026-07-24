using GestionFormationsIA.Web.Data;
using GestionFormationsIA.Web.Models;
using GestionFormationsIA.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionFormationsIA.Web.Controllers;

[Authorize]
public class LearnerController(ApplicationDbContext db, UserManager<ApplicationUser> users, IAvatarService avatar) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var query = db.Formations.Include(f => f.Category).Include(f => f.Trainer).Include(f => f.Modules).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(f => f.Title.Contains(search) || f.Description.Contains(search));
        if (categoryId.HasValue) query = query.Where(f => f.CategoryId == categoryId.Value);

        return View(new CatalogViewModel
        {
            Formations = await query.OrderBy(f => f.Title).ToListAsync(),
            Categories = await db.Categories.OrderBy(c => c.Name).ToListAsync(),
            Search = search?.Trim() ?? "",
            CategoryId = categoryId
        });
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var item = await db.Formations
            .Include(f => f.Category).Include(f => f.Trainer)
            .Include(f => f.Modules.OrderBy(m => m.Order)).ThenInclude(m => m.Contents)
            .FirstOrDefaultAsync(f => f.Id == id);
        if (item is null) return NotFound();

        var userId = users.GetUserId(User);
        ViewBag.IsEnrolled = userId is not null && await db.Enrollments.AnyAsync(e => e.FormationId == id && e.UserId == userId);
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Enroll(int id)
    {
        var userId = users.GetUserId(User)!;
        if (!await db.Formations.AnyAsync(f => f.Id == id)) return NotFound();
        if (!await db.Enrollments.AnyAsync(e => e.FormationId == id && e.UserId == userId))
        {
            db.Enrollments.Add(new Enrollment { UserId = userId, FormationId = id });
            try
            {
                await db.SaveChangesAsync();
                TempData["Success"] = "Inscription confirmée. Votre parcours est prêt.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Cette inscription existe déjà ou n’a pas pu être enregistrée.";
            }
        }
        else TempData["Success"] = "Vous êtes déjà inscrit à cette formation.";
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> MyCourses()
    {
        var userId = users.GetUserId(User)!;
        var enrollments = await db.Enrollments.Where(e => e.UserId == userId)
            .Include(e => e.Formation).ThenInclude(f => f!.Trainer)
            .Include(e => e.Formation).ThenInclude(f => f!.Category)
            .Include(e => e.Formation).ThenInclude(f => f!.Modules.OrderBy(m => m.Order)).ThenInclude(m => m.Contents)
            .OrderByDescending(e => e.EnrollmentDate).ToListAsync();
        return View(enrollments);
    }

    public async Task<IActionResult> Space()
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();
        var enrollments = await db.Enrollments.Where(e => e.UserId == user.Id)
            .Include(e => e.Formation).ThenInclude(f => f!.Trainer)
            .Include(e => e.Formation).ThenInclude(f => f!.Category)
            .Include(e => e.Formation).ThenInclude(f => f!.Modules.OrderBy(m => m.Order)).ThenInclude(m => m.Contents)
            .OrderByDescending(e => e.EnrollmentDate).ToListAsync();
        var displayName = (await users.GetClaimsAsync(user)).FirstOrDefault(c => c.Type == "display_name")?.Value;
        return View(new LearnerSpaceViewModel
        {
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? user.Email ?? user.UserName ?? "Apprenant" : displayName,
            Email = user.Email ?? user.UserName ?? "",
            Enrollments = enrollments,
            SuggestedModule = enrollments.SelectMany(e => e.Formation?.Modules ?? []).OrderBy(m => m.Order).FirstOrDefault()
        });
    }

    public async Task<IActionResult> Lesson(int id)
    {
        var content = await db.LessonContents
            .Include(c => c.Module).ThenInclude(m => m!.Formation)
            .Include(c => c.Questions).ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (content is null) return NotFound();
        if (!await CanAccessFormationAsync(content.Module!.FormationId)) return Forbid();
        return View(content);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitQuiz(int id, Dictionary<int, int> answers)
    {
        var quiz = await db.LessonContents.Include(c => c.Module).Include(c => c.Questions).ThenInclude(q => q.Answers).FirstOrDefaultAsync(c => c.Id == id);
        if (quiz is null) return NotFound();
        if (!await CanAccessFormationAsync(quiz.Module!.FormationId)) return Forbid();
        if (quiz.Type != LessonContentType.Quiz) return BadRequest();
        if (quiz.Questions.Count == 0)
        {
            TempData["Error"] = "Ce quiz ne contient encore aucune question.";
            return RedirectToAction(nameof(Lesson), new { id });
        }
        if (quiz.Questions.Any(q => q.Answers.Count == 0 || !q.Answers.Any(a => a.IsCorrect)))
        {
            TempData["Error"] = "Ce quiz est incomplet et ne peut pas encore être validé.";
            return RedirectToAction(nameof(Lesson), new { id });
        }
        var validSubmission = quiz.Questions.All(q =>
            answers.TryGetValue(q.Id, out var answerId) && q.Answers.Any(a => a.Id == answerId));
        if (!validSubmission)
        {
            TempData["Error"] = "Répondez à toutes les questions avant de valider le quiz.";
            return RedirectToAction(nameof(Lesson), new { id });
        }
        var score = quiz.Questions.Count(q => answers.TryGetValue(q.Id, out var answerId) && q.Answers.Any(a => a.Id == answerId && a.IsCorrect));
        TempData["QuizResult"] = $"Score : {score}/{quiz.Questions.Count}";
        return RedirectToAction(nameof(Lesson), new { id });
    }

    public async Task<IActionResult> Avatar(int id)
    {
        var module = await db.Modules.Include(m => m.Formation).Include(m => m.Contents).FirstOrDefaultAsync(m => m.Id == id);
        if (module is null) return NotFound();
        if (!await CanAccessFormationAsync(module.FormationId)) return Forbid();
        var session = await avatar.CreateSessionAsync(module.Title);
        return View(new AvatarPageViewModel
        {
            Module = module,
            IsConfigured = session.IsConfigured,
            AgentId = session.AgentId,
            ConfigurationMessage = session.Message
        });
    }

    private async Task<bool> CanAccessFormationAsync(int formationId)
    {
        if (User.IsInRole("Administrateur")) return true;
        var userId = users.GetUserId(User);
        return userId is not null && await db.Enrollments.AnyAsync(e => e.FormationId == formationId && e.UserId == userId);
    }
}
