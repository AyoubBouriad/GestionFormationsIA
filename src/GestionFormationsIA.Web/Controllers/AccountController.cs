using System.ComponentModel.DataAnnotations;
using GestionFormationsIA.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GestionFormationsIA.Web.Controllers;

public class LoginViewModel { [Required, EmailAddress] public string Email { get; set; } = ""; [Required, DataType(DataType.Password)] public string Password { get; set; } = ""; public bool RememberMe { get; set; } }
public class RegisterViewModel { [Required, EmailAddress] public string Email { get; set; } = ""; [Required, DataType(DataType.Password), MinLength(6)] public string Password { get; set; } = ""; [Required, DataType(DataType.Password), Compare(nameof(Password))] public string ConfirmPassword { get; set; } = ""; }

public class AccountController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn) : Controller
{
    [AllowAnonymous] public IActionResult Login(string? returnUrl = null) { ViewBag.ReturnUrl = returnUrl; return View(); }
    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(model);
        var result = await signIn.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, true);
        if (result.Succeeded) return Redirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "/");
        ModelState.AddModelError("", result.IsLockedOut ? "Compte temporairement verrouillé." : "Email ou mot de passe incorrect.");
        return View(model);
    }
    [AllowAnonymous] public IActionResult Register() => View();
    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
        var result = await users.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            var roleResult = await users.AddToRoleAsync(user, "Apprenant");
            if (!roleResult.Succeeded)
            {
                await users.DeleteAsync(user);
                foreach (var error in roleResult.Errors) ModelState.AddModelError("", error.Description);
                return View(model);
            }
            await signIn.SignInAsync(user, false);
            return RedirectToAction("Index", "Learner");
        }
        foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
        return View(model);
    }
    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout() { await signIn.SignOutAsync(); return RedirectToAction("Index", "Home"); }
    [AllowAnonymous] public IActionResult AccessDenied() => View();
}
