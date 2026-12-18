using Libreria.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.Controllers;

// Login, registro, cierre de sesión y página de acceso denegado
public class AccountController : Controller
{
    private readonly UserManager<IdentityUser> _usuarios;
    private readonly SignInManager<IdentityUser> _signIn;

    public AccountController(UserManager<IdentityUser> usuarios, SignInManager<IdentityUser> signIn)
    {
        _usuarios = usuarios;
        _signIn = signIn;
    }

    [HttpGet, AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(vm);

        var resultado = await _signIn.PasswordSignInAsync(vm.Email, vm.Password, vm.Recordarme, lockoutOnFailure: true);

        if (resultado.Succeeded)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, resultado.IsLockedOut
            ? "Cuenta bloqueada temporalmente por demasiados intentos. Intente más tarde."
            : "Correo o contraseña incorrectos.");
        return View(vm);
    }

    [HttpGet, AllowAnonymous]
    public IActionResult Register() => View(new RegisterViewModel());

    // Todo usuario que se registra desde la web recibe SIEMPRE el rol "Usuario" (nunca "Admin")
    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = new IdentityUser { UserName = vm.Email, Email = vm.Email };
        var resultado = await _usuarios.CreateAsync(user, vm.Password);

        if (resultado.Succeeded)
        {
            await _usuarios.AddToRoleAsync(user, "Usuario");
            await _signIn.SignInAsync(user, isPersistent: false);
            TempData["Exito"] = "Cuenta creada correctamente. ¡Bienvenido!";
            return RedirectToAction("Index", "Home");
        }

        foreach (var error in resultado.Errors)
            ModelState.AddModelError(string.Empty, error.Description);
        return View(vm);
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signIn.SignOutAsync();
        TempData["Exito"] = "Sesión cerrada.";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet, AllowAnonymous]
    public IActionResult AccessDenied() => View();
}
