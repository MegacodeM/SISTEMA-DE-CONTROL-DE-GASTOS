using ControlGastos.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ControlGastos.Web.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signIn;
    private readonly UserManager<ApplicationUser> _userMgr;

    public AccountController(SignInManager<ApplicationUser> signIn, UserManager<ApplicationUser> userMgr)
    {
        _signIn = signIn;
        _userMgr = userMgr;
    }

    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password, bool recordarme, string? returnUrl = null)
    {
        var result = await _signIn.PasswordSignInAsync(email, password, recordarme, false);
        if (result.Succeeded)
            return LocalRedirect(returnUrl ?? "/");

        ModelState.AddModelError("", "Correo o contraseña incorrectos.");
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [AllowAnonymous]
    public IActionResult Register() => View();

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(string nombre, string email, string password, string confirmar)
    {
        if (password != confirmar)
        {
            ModelState.AddModelError("", "Las contraseñas no coinciden.");
            return View();
        }

        var user = new ApplicationUser { UserName = email, Email = email, NombreCompleto = nombre, EmailConfirmed = true };
        var result = await _userMgr.CreateAsync(user, password);

        if (result.Succeeded)
        {
            await _signIn.SignInAsync(user, false);
            TempData["Exito"] = $"¡Bienvenido, {nombre}! Tu cuenta fue creada correctamente.";
            return RedirectToAction("Index", "Home");
        }

        foreach (var e in result.Errors)
            ModelState.AddModelError("", e.Description);

        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signIn.SignOutAsync();
        return RedirectToAction("Login");
    }
}
