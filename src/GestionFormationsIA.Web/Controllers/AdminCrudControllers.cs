using GestionFormationsIA.Web.Data;
using GestionFormationsIA.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionFormationsIA.Web.Controllers;

[Authorize(Roles = "Administrateur")]
public class CategoriesController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Categories.OrderBy(c => c.Name).ToListAsync());
    public async Task<IActionResult> Details(int id) => await db.Categories.Include(c => c.Formations).FirstOrDefaultAsync(c => c.Id == id) is { } x ? View(x) : NotFound();
    public IActionResult Create() => View("Form", new Category());
    public async Task<IActionResult> Edit(int id) => await db.Categories.FindAsync(id) is { } x ? View("Form", x) : NotFound();
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Save(Category model) { if (!ModelState.IsValid) return View("Form", model); var created = model.Id == 0; if (created) db.Add(model); else db.Update(model); await db.SaveChangesAsync(); TempData["Success"] = created ? "Catégorie créée." : "Catégorie mise à jour."; return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Delete(int id) => await db.Categories.FindAsync(id) is { } x ? View(x) : NotFound();
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken] public async Task<IActionResult> DeleteConfirmed(int id) { var x = await db.Categories.FindAsync(id); if (x is not null) { db.Remove(x); try { await db.SaveChangesAsync(); } catch (DbUpdateException) { TempData["Error"] = "Suppression impossible : cette catégorie est utilisée."; } } return RedirectToAction(nameof(Index)); }
}

[Authorize(Roles = "Administrateur")]
public class TrainersController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Trainers.OrderBy(t => t.LastName).ToListAsync());
    public async Task<IActionResult> Details(int id) => await db.Trainers.Include(t => t.Formations).FirstOrDefaultAsync(t => t.Id == id) is { } x ? View(x) : NotFound();
    public IActionResult Create() => View("Form", new Trainer());
    public async Task<IActionResult> Edit(int id) => await db.Trainers.FindAsync(id) is { } x ? View("Form", x) : NotFound();
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Save(Trainer model) { if (!ModelState.IsValid) return View("Form", model); var created = model.Id == 0; if (created) db.Add(model); else db.Update(model); await db.SaveChangesAsync(); TempData["Success"] = created ? "Formateur créé." : "Formateur mis à jour."; return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Delete(int id) => await db.Trainers.FindAsync(id) is { } x ? View(x) : NotFound();
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken] public async Task<IActionResult> DeleteConfirmed(int id) { var x = await db.Trainers.FindAsync(id); if (x is not null) { db.Remove(x); try { await db.SaveChangesAsync(); } catch (DbUpdateException) { TempData["Error"] = "Suppression impossible : ce formateur est affecté à une formation."; } } return RedirectToAction(nameof(Index)); }
}

[Authorize(Roles = "Administrateur")]
public class FormationsController(ApplicationDbContext db) : Controller
{
    private async Task Selects() { ViewBag.CategoryId = new SelectList(await db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name"); ViewBag.TrainerId = new SelectList(await db.Trainers.OrderBy(t => t.LastName).ToListAsync(), "Id", "FullName"); }
    public async Task<IActionResult> Index() => View(await db.Formations.Include(f => f.Category).Include(f => f.Trainer).OrderBy(f => f.Title).ToListAsync());
    public async Task<IActionResult> Details(int id) => await db.Formations.Include(f => f.Category).Include(f => f.Trainer).Include(f => f.Modules.OrderBy(m => m.Order)).FirstOrDefaultAsync(f => f.Id == id) is { } x ? View(x) : NotFound();
    public async Task<IActionResult> Create() { await Selects(); return View("Form", new Formation()); }
    public async Task<IActionResult> Edit(int id) { var x = await db.Formations.FindAsync(id); if (x is null) return NotFound(); await Selects(); return View("Form", x); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Save(Formation model) { if (!ModelState.IsValid) { await Selects(); return View("Form", model); } var created = model.Id == 0; if (created) db.Add(model); else db.Update(model); await db.SaveChangesAsync(); TempData["Success"] = created ? "Formation créée." : "Formation mise à jour."; return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Delete(int id) => await db.Formations.FindAsync(id) is { } x ? View(x) : NotFound();
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken] public async Task<IActionResult> DeleteConfirmed(int id) { var x = await db.Formations.FindAsync(id); if (x is not null) { db.Remove(x); await db.SaveChangesAsync(); } return RedirectToAction(nameof(Index)); }
}

[Authorize(Roles = "Administrateur")]
public class ModulesController(ApplicationDbContext db) : Controller
{
    private async Task Selects() => ViewBag.FormationId = new SelectList(await db.Formations.OrderBy(f => f.Title).ToListAsync(), "Id", "Title");
    public async Task<IActionResult> Index() => View(await db.Modules.Include(m => m.Formation).OrderBy(m => m.Formation!.Title).ThenBy(m => m.Order).ToListAsync());
    public async Task<IActionResult> Details(int id) => await db.Modules.Include(m => m.Formation).Include(m => m.Contents).FirstOrDefaultAsync(m => m.Id == id) is { } x ? View(x) : NotFound();
    public async Task<IActionResult> Create(int? formationId) { await Selects(); return View("Form", new CourseModule { FormationId = formationId ?? 0 }); }
    public async Task<IActionResult> Edit(int id) { var x = await db.Modules.FindAsync(id); if (x is null) return NotFound(); await Selects(); return View("Form", x); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Save(CourseModule model) { if (!ModelState.IsValid) { await Selects(); return View("Form", model); } var created = model.Id == 0; if (created) db.Add(model); else db.Update(model); await db.SaveChangesAsync(); TempData["Success"] = created ? "Module créé." : "Module mis à jour."; return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Delete(int id) => await db.Modules.FindAsync(id) is { } x ? View(x) : NotFound();
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken] public async Task<IActionResult> DeleteConfirmed(int id) { var x = await db.Modules.FindAsync(id); if (x is not null) { db.Remove(x); await db.SaveChangesAsync(); } return RedirectToAction(nameof(Index)); }
}

[Authorize(Roles = "Administrateur")]
public class LessonContentsController(ApplicationDbContext db) : Controller
{
    private async Task Selects() => ViewBag.ModuleId = new SelectList(await db.Modules.Include(m => m.Formation).OrderBy(m => m.Formation!.Title).ThenBy(m => m.Order).Select(m => new { m.Id, Name = m.Formation!.Title + " — " + m.Title }).ToListAsync(), "Id", "Name");
    public async Task<IActionResult> Index() => View(await db.LessonContents.Include(c => c.Module).ThenInclude(m => m!.Formation).OrderBy(c => c.Module!.Formation!.Title).ThenBy(c => c.Title).ToListAsync());
    public async Task<IActionResult> Details(int id) => await db.LessonContents.Include(c => c.Module).Include(c => c.Questions).ThenInclude(q => q.Answers).FirstOrDefaultAsync(c => c.Id == id) is { } x ? View(x) : NotFound();
    public async Task<IActionResult> Create(int? moduleId, LessonContentType? type) { await Selects(); return View("Form", new LessonContent { ModuleId = moduleId ?? 0, Type = type ?? LessonContentType.Cours }); }
    public async Task<IActionResult> Edit(int id) { var x = await db.LessonContents.FindAsync(id); if (x is null) return NotFound(); await Selects(); return View("Form", x); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Save(LessonContent model) { if (!ModelState.IsValid) { await Selects(); return View("Form", model); } var created = model.Id == 0; if (created) db.Add(model); else db.Update(model); await db.SaveChangesAsync(); TempData["Success"] = created ? "Contenu créé." : "Contenu mis à jour."; return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Delete(int id) => await db.LessonContents.FindAsync(id) is { } x ? View(x) : NotFound();
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken] public async Task<IActionResult> DeleteConfirmed(int id) { var x = await db.LessonContents.FindAsync(id); if (x is not null) { db.Remove(x); await db.SaveChangesAsync(); } return RedirectToAction(nameof(Index)); }
}

[Authorize(Roles = "Administrateur")]
public class QuizQuestionsController(ApplicationDbContext db) : Controller
{
    private async Task Selects() => ViewBag.LessonContentId = new SelectList(await db.LessonContents.Where(c => c.Type == LessonContentType.Quiz).OrderBy(c => c.Title).ToListAsync(), "Id", "Title");
    public async Task<IActionResult> Index() => View(await db.QuizQuestions.Include(q => q.LessonContent).Include(q => q.Answers).ToListAsync());
    public async Task<IActionResult> Details(int id) => await db.QuizQuestions.Include(q => q.LessonContent).Include(q => q.Answers).FirstOrDefaultAsync(q => q.Id == id) is { } x ? View(x) : NotFound();
    public async Task<IActionResult> Create(int? lessonContentId) { await Selects(); return View("Form", new QuizQuestion { LessonContentId = lessonContentId ?? 0 }); }
    public async Task<IActionResult> Edit(int id) { var x = await db.QuizQuestions.FindAsync(id); if (x is null) return NotFound(); await Selects(); return View("Form", x); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Save(QuizQuestion model) { if (!ModelState.IsValid) { await Selects(); return View("Form", model); } var created = model.Id == 0; if (created) db.Add(model); else db.Update(model); await db.SaveChangesAsync(); TempData["Success"] = created ? "Question créée." : "Question mise à jour."; return RedirectToAction(nameof(Details), new { id = model.Id }); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> AddAnswer(int questionId, string answerText, bool isCorrect) { if (!await db.QuizQuestions.AnyAsync(q => q.Id == questionId)) return NotFound(); if (!string.IsNullOrWhiteSpace(answerText)) { if (isCorrect) foreach (var a in await db.QuizAnswers.Where(a => a.QuizQuestionId == questionId).ToListAsync()) a.IsCorrect = false; db.Add(new QuizAnswer { QuizQuestionId = questionId, AnswerText = answerText.Trim(), IsCorrect = isCorrect }); await db.SaveChangesAsync(); TempData["Success"] = "Réponse ajoutée."; } else TempData["Error"] = "Le texte de la réponse est obligatoire."; return RedirectToAction(nameof(Details), new { id = questionId }); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> DeleteAnswer(int id) { var x = await db.QuizAnswers.FindAsync(id); var q = x?.QuizQuestionId; if (x is not null) { db.Remove(x); await db.SaveChangesAsync(); TempData["Success"] = "Réponse supprimée."; } return RedirectToAction(nameof(Details), new { id = q }); }
    public async Task<IActionResult> Delete(int id) => await db.QuizQuestions.FindAsync(id) is { } x ? View(x) : NotFound();
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken] public async Task<IActionResult> DeleteConfirmed(int id) { var x = await db.QuizQuestions.FindAsync(id); if (x is not null) { db.Remove(x); await db.SaveChangesAsync(); } return RedirectToAction(nameof(Index)); }
}
