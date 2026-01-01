using System.Threading.Tasks;
using gradnjapro.Models;
using gradnjapro.Models.AccountViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

[Authorize(Roles = "UserAdmin, SuperAdmin")]
public class AccountController : Controller
{
	private readonly UserManager<ApplicationUser> _userManager;

	private readonly SignInManager<ApplicationUser> _signInManager;

	private readonly ILogger _logger;

	private readonly ApplicationDbContext _context;

	public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ILoggerFactory loggerFactory, ApplicationDbContext context)
	{
		_userManager = userManager;
		_signInManager = signInManager;
		_logger = loggerFactory.CreateLogger<AccountController>();
		_context = context;
	}

	[HttpGet]
	[AllowAnonymous]
	public async Task<IActionResult> Login(string returnUrl = null)
	{
		await base.HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
		base.ViewData["ReturnUrl"] = returnUrl;
		return View();
	}

	[HttpPost]
	[AllowAnonymous]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
	{
		base.ViewData["ReturnUrl"] = returnUrl;
		if (base.ModelState.IsValid)
		{
			if (await _userManager.FindByNameAsync(model.UserName) == null)
			{
				base.ModelState.AddModelError(string.Empty, "Uneti korisnik ne postoji.");
				return View(model);
			}
			Microsoft.AspNetCore.Identity.SignInResult signInResult = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, lockoutOnFailure: false);
			if (signInResult.Succeeded)
			{
				_logger.LogInformation(1, "Korisnik je prijavljen.");
				return RedirectToLocal(returnUrl);
			}
			if (signInResult.IsLockedOut)
			{
				_logger.LogWarning(2, "Korisnički nalog je otključan.");
				return View("Lockout");
			}
			base.ModelState.AddModelError(string.Empty, "Neispravan pokušaj prijave.");
			return View(model);
		}
		return View(model);
	}

	[HttpGet]
	public IActionResult Register(string returnUrl = null)
	{
		base.ViewData["ReturnUrl"] = returnUrl;
		return View();
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Register(RegisterViewModel model, string returnUrl = null)
	{
		base.ViewData["ReturnUrl"] = returnUrl;
		if (base.ModelState.IsValid)
		{
			ApplicationUser applicationUser = new ApplicationUser
			{
				UserName = model.UserName,
				Email = model.Email,
				FirstName = model.FirstName,
				LastName = model.LastName
			};
			if (await _context.ApplicationUser.AddAsync(applicationUser) == null)
			{
				AddCustomizeError("Greška u toku kreiranja naloga");
				return View(model);
			}
			IdentityResult identityResult = await _userManager.CreateAsync(applicationUser, model.Password);
			if (identityResult.Succeeded)
			{
				await _signInManager.SignInAsync(applicationUser, isPersistent: false);
				_logger.LogInformation(3, "Korisnički nalog i lozinka su kreirani.");
				return RedirectToLocal(returnUrl);
			}
			AddErrors(identityResult);
			return View(model);
		}
		return View(model);
	}

	private void AddCustomizeError(string error)
	{
		base.ModelState.AddModelError(error, error);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Logout()
	{
		await _signInManager.SignOutAsync();
		_logger.LogInformation(4, "Korisnik je odjavljen.");
		return RedirectToAction("Index", "Home");
	}

	[HttpGet]
	[AllowAnonymous]
	public IActionResult ForgotPassword()
	{
		return View();
	}


    // GET: /Account/ResetPassword
    [HttpGet]
    [AllowAnonymous]
    public IActionResult ResetPassword(string id = null)
    {
        return id == null ? View("Error") : View();
    }

    //
    // POST: /Account/ResetPassword
    [HttpPost]
    //[AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        var user = await _userManager.FindByIdAsync(model.Id);
        if (user == null)
        {
            // Ne postoji korisnik
            return RedirectToAction(nameof(AccountController.ResetPasswordConfirmation), "Account");
        }
		await _userManager.RemovePasswordAsync(user);
		var result = await _userManager.AddPasswordAsync(user, model.Password);
        if (result.Succeeded)
        {
            return RedirectToAction(nameof(AccountController.ResetPasswordConfirmation), "Account");
        }
        AddErrors(result);
        return View();
    }

    //
    // GET: /Account/ResetPasswordConfirmation
    [HttpGet]
    [AllowAnonymous]
    public IActionResult ResetPasswordConfirmation()
    {
        return View();
    }

    [HttpGet]
	public IActionResult AccessDenied()
	{
		return View();
	}

	private void AddErrors(IdentityResult result)
	{
		foreach (IdentityError error in result.Errors)
		{
			base.ModelState.AddModelError(string.Empty, error.Description);
		}
	}

	private IActionResult RedirectToLocal(string returnUrl)
	{
		if (base.Url.IsLocalUrl(returnUrl))
		{
			return Redirect(returnUrl);
		}
		return RedirectToAction("Index", "Home");
	}
}