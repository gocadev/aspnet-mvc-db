using System.Collections.Generic;
using System.Threading.Tasks;
using gradnjapro.Models;
using gradnjapro.Models.ManageViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

[Authorize(Roles = "SuperAdmin")]
public class ManageController : Controller
{
	public enum ManageMessageId
	{
		AddLoginSuccess,
		ChangePasswordSuccess,
		SetPasswordSuccess,
		RemoveLoginSuccess,
		Error
	}

	private readonly ApplicationDbContext _context;

	private readonly UserManager<ApplicationUser> _userManager;

	private readonly SignInManager<ApplicationUser> _signInManager;

	private readonly ILogger _logger;

	public ManageController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ILoggerFactory loggerFactory)
	{
		_context = context;
		_userManager = userManager;
		_signInManager = signInManager;
		_logger = loggerFactory.CreateLogger<ManageController>();
	}

	[HttpGet]
	public async Task<IActionResult> Index(ManageMessageId? message = null)
	{
		base.ViewData["StatusMessage"] = ((message == ManageMessageId.ChangePasswordSuccess) ? "Lozinka je uspešno promenjena." : ((message == ManageMessageId.SetPasswordSuccess) ? "Lozinka je uspešno postavljena." : ((message == ManageMessageId.Error) ? "Greška prilikom postavljanja lozinke." : "")));
		ApplicationUser user = await GetCurrentUserAsync();
		if (user == null)
		{
			return View("Error");
		}
		IndexViewModel indexViewModel = new IndexViewModel();
		IndexViewModel indexViewModel2 = indexViewModel;
		indexViewModel2.HasPassword = await _userManager.HasPasswordAsync(user);
		IndexViewModel indexViewModel3 = indexViewModel;
		indexViewModel3.Logins = await _userManager.GetLoginsAsync(user);
		return View(indexViewModel);
	}

	[HttpGet]
	public IActionResult ChangePassword()
	{
		return View();
	}

	[Authorize(Roles = "UserAdmin, SuperAdmin")]
	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
	{
		if (!base.ModelState.IsValid)
		{
			return View(model);
		}
		ApplicationUser user = await GetCurrentUserAsync();
		if (user != null)
		{
			IdentityResult identityResult = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
			if (identityResult.Succeeded)
			{
				await _signInManager.SignInAsync(user, isPersistent: false);
				_logger.LogInformation(3, "Lozinka je uspešno promenjena");
				return RedirectToAction("Index", new
				{
					Message = ManageMessageId.ChangePasswordSuccess
				});
			}
			AddErrors(identityResult);
			return View(model);
		}
		return RedirectToAction("Index", new
		{
			Message = ManageMessageId.Error
		});
	}

	[HttpGet]
	public IActionResult SetPassword()
	{
		return View();
	}

	[HttpGet]
	public async Task<IActionResult> ManageLogins(ManageMessageId? message = null)
	{
		base.ViewData["StatusMessage"] = ((message == ManageMessageId.RemoveLoginSuccess) ? "Eksterno logovanje je uklonjeno." : ((message == ManageMessageId.AddLoginSuccess) ? "Eksterno logovanje je dodato." : ((message == ManageMessageId.Error) ? "Greška." : "")));
		ApplicationUser user = await GetCurrentUserAsync();
		if (user == null)
		{
			return View("Error");
		}
		IList<UserLoginInfo> list = await _userManager.GetLoginsAsync(user);
		base.ViewData["ShowRemoveButton"] = user.PasswordHash != null || list.Count > 1;
		return View(new ManageLoginsViewModel
		{
			CurrentLogins = list
		});
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_userManager.Dispose();
		}
		base.Dispose(disposing);
	}

	private void AddErrors(IdentityResult result)
	{
		foreach (IdentityError error in result.Errors)
		{
			base.ModelState.AddModelError(string.Empty, error.Description);
		}
	}

	private Task<ApplicationUser> GetCurrentUserAsync()
	{
		return _userManager.GetUserAsync(base.HttpContext.User);
	}
}
