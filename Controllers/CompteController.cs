using Boutique.Models;
using Boutique.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Boutique.Controllers;

public class CompteController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;     // gère les comptes
    private readonly SignInManager<ApplicationUser> _signInManager; // gère la connexion

    public CompteController(UserManager<ApplicationUser> userManager,
                            SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // ---------- INSCRIPTION ----------

    // GET /Compte/Register : affiche le formulaire d'inscription
    [HttpGet]
    public IActionResult Register() => View();

    // POST /Compte/Register : traite le formulaire d'inscription
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            Nom = model.Nom,
            Prenom = model.Prenom,
            Adresse = model.Adresse
        };

        var resultat = await _userManager.CreateAsync(user, model.MotDePasse);

        if (resultat.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "Client");
            await _signInManager.SignInAsync(user, isPersistent: false);

            TempData["Message"] = $"Bienvenue au Petit Souk, {user.Prenom} ! Votre compte est prêt.";
            return RedirectToAction("Index", "Home");
        }

        foreach (var erreur in resultat.Errors)
            ModelState.AddModelError(string.Empty, erreur.Description);

        return View(model);
    }

    // ---------- CONNEXION ----------

    // GET /Compte/Login
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    // POST /Compte/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(model);

        var resultat = await _signInManager.PasswordSignInAsync(
            model.Email, model.MotDePasse, model.SeSouvenir, lockoutOnFailure: false);

        if (resultat.Succeeded)
        {
            var utilisateur = await _userManager.FindByEmailAsync(model.Email);
            TempData["Message"] = $"Bon retour parmi nous, {utilisateur?.Prenom} !";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, "Email ou mot de passe incorrect");
        return View(model);
    }

    // ---------- DÉCONNEXION ----------

    // POST /Compte/Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        // On lit tout AVANT de déconnecter
        var utilisateur = await _userManager.GetUserAsync(User);
        var estAdmin = User.IsInRole("Admin");

        await _signInManager.SignOutAsync();

        TempData["Message"] = estAdmin
            ? $"À bientôt, {utilisateur?.Prenom} ! La boutique est entre de bonnes mains."
            : $"À bientôt, {utilisateur?.Prenom} ! Votre panier vous attendra.";

        return RedirectToAction("Index", "Home");
    }

    // ---------- ACCÈS REFUSÉ ----------

    // GET /Compte/AccesRefuse
    public IActionResult AccesRefuse()
    {
        return View();
    }
}