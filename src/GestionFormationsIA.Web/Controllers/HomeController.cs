using System.Diagnostics;
using GestionFormationsIA.Web.Data;
using GestionFormationsIA.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionFormationsIA.Web.Controllers;

public class HomeController(ApplicationDbContext db, UserManager<ApplicationUser> users) : Controller
{
    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            FeaturedFormations = await db.Formations
                .Include(f => f.Category).Include(f => f.Trainer).Include(f => f.Modules)
                .OrderByDescending(f => f.CreatedAt).Take(6).ToListAsync(),
            FormationCount = await db.Formations.CountAsync(),
            ModuleCount = await db.Modules.CountAsync(),
            LearnerCount = (await users.GetUsersInRoleAsync("Apprenant")).Count,
            QuizCount = await db.LessonContents.CountAsync(c => c.Type == LessonContentType.Quiz)
        };
        return View(model);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult HttpStatus(int code)
    {
        Response.StatusCode = code;
        return View(code);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
