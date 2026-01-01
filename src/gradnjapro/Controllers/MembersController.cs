// gradnjapro.Controllers.MembersController
using System.Linq;
using System.Threading.Tasks;
using gradnjapro.Models;
using gradnjapro.Models.AccountViewModels;
using gradnjapro.Models.ManageViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Primitives;

[Authorize(Roles = "SuperAdmin")]
public class MembersController : Controller
{
	private readonly ApplicationDbContext _context;

	private readonly UserManager<ApplicationUser> _userManager;

	public MembersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
	{
		_context = context;
		_userManager = userManager;
	}

	[HttpGet]
	public async Task<IActionResult> Index()
	{
		IQueryable<ManageUserViewModel> queryable = _context.Users.Select((ApplicationUser user) => new ManageUserViewModel
		{
			Id = user.Id,
			FirstName = user.FirstName,
			LastName = user.LastName,
			Email = user.Email,
			LockoutEnabled = user.LockoutEnabled,
			LockoutEnd = user.LockoutEnd,
			UserName = user.UserName,
			Status = user.Status
		});
		if (queryable == null)
		{
			return NotFound();
		}
		return View(await queryable.ToListAsync());
	}

	[HttpGet]
	public async Task<IActionResult> Details(string id)
	{
		IQueryable<ManageUserViewModel> queryable = from user in _context.ApplicationUser
													where user.Id == id
													select new ManageUserViewModel
													{
														Id = user.Id,
														FirstName = user.FirstName,
														LastName = user.LastName,
														Email = user.Email,
														LockoutEnabled = user.LockoutEnabled,
														LockoutEnd = user.LockoutEnd,
														UserName = user.UserName,
														Status = user.Status
													};
		if (id == null || id == "")
		{
			return NotFound();
		}
		if (queryable == null)
		{
			return NotFound();
		}
		return View(await queryable.SingleOrDefaultAsync());
	}

	private void RolesDropDownList(object selectedRoles = null)
	{
		IOrderedQueryable<ApplicationRole> items = _context.Roles.OrderBy((ApplicationRole d) => d.Name);
		base.ViewBag.RoleName = new SelectList(items, "Name", "Name", selectedRoles);
	}

	public IActionResult Create()
	{
		RolesDropDownList();
		return View();
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create([Bind(new string[] { "FirstName, LastName, Password, Email, LockoutEnable, LockoutEnd, UserName, Status" })] ManageUserViewModel model)
	{
		_ = 2;
		try
		{
			if (base.ModelState.IsValid)
			{
				if (await _userManager.FindByNameAsync(model.UserName) != null)
				{
					base.ModelState.AddModelError(string.Empty, "Uneti korisnik postoji.");
					return View(model);
				}
				ApplicationUser appUser = new ApplicationUser
				{
					Email = model.Email,
					LockoutEnabled = model.LockoutEnabled,
					LockoutEnd = model.LockoutEnd,
					UserName = model.UserName,
					FirstName = model.FirstName,
					LastName = model.LastName,
					Status = model.Status
				};
				if (await _context.ApplicationUser.AddAsync(appUser) == null)
				{
					AddCustomizeError("Greška u toku kreiranja naloga");
					return View(model);
				}
				if ((await _userManager.CreateAsync(appUser, model.Password)).Succeeded)
				{
					return RedirectToAction("Index");
				}
			}
		}
		catch (RetryLimitExceededException)
		{
			base.ModelState.AddModelError("", "Promene nisu sačuvane. Pokušajte ponovo, ako problem i dalje postoji obratite se administratoru.");
		}
		return View(model);
	}

	private void AddCustomizeError(string error)
	{
		base.ModelState.AddModelError(error, error);
	}

	public async Task<IActionResult> Edit(string id)
	{
		IQueryable<ManageUserViewModel> queryable = from user in _context.ApplicationUser
													where user.Id == id
													select new ManageUserViewModel
													{
														Id = user.Id,
														FirstName = user.FirstName,
														LastName = user.LastName,
														Email = user.Email,
														LockoutEnabled = user.LockoutEnabled,
														LockoutEnd = user.LockoutEnd,
														UserName = user.UserName,
														Status = user.Status
													};
		if (queryable == null)
		{
			return NotFound();
		}
		RolesDropDownList();
		return View(await queryable.SingleOrDefaultAsync());
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit([Bind(new string[] { "Id, FirstName, LastName, Password, Email, LockoutEnable, LockoutEnd, UserName, Status" })] ManageUserViewModel model)
	{
		if (base.ModelState.IsValid)
		{
			try
			{
				ApplicationUser appUser = _context.Users.Where((ApplicationUser i) => i.Id == model.Id).SingleOrDefault();
				appUser.Email = model.Email;
				appUser.LockoutEnabled = model.LockoutEnabled;
				appUser.LockoutEnd = model.LockoutEnd;
				appUser.UserName = model.UserName;
				if (model.Password != null)
				{
					string newPassword = model.Password;
					string token = await _userManager.GeneratePasswordResetTokenAsync(appUser);
					IdentityResult identityResult = await _userManager.ResetPasswordAsync(appUser, token, newPassword);
					if (!identityResult.Succeeded)
					{
						AddCustomizeError(identityResult.ToString());
						return View(model);
					}
				}
				await _userManager.UpdateAsync(appUser);
				ApplicationUser applicationUser = _context.ApplicationUser.Where((ApplicationUser m) => m.Id == model.Id).Single();
				applicationUser.FirstName = model.FirstName;
				applicationUser.LastName = model.LastName;
				applicationUser.Status = model.Status;
				EntityEntry<ApplicationUser> entityEntry = _context.ApplicationUser.Update(applicationUser);
				if (entityEntry == null)
				{
					AddCustomizeError("Greška u prijavi");
					return View(model);
				}
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!_userManager.Users.Any((ApplicationUser e) => e.Id == model.Id))
				{
					return NotFound();
				}
				throw;
			}
			return RedirectToAction("Index");
		}
		return View(model);
	}

	public async Task<IActionResult> Delete(string id)
	{
		if (id == null)
		{
			return NotFound();
		}
		IQueryable<ManageUserViewModel> queryable = from user in _context.ApplicationUser
													where user.Id == id
													select new ManageUserViewModel
													{
														Id = user.Id,
														FirstName = user.FirstName,
														LastName = user.LastName,
														Email = user.Email,
														LockoutEnabled = user.LockoutEnabled,
														LockoutEnd = user.LockoutEnd,
														UserName = user.UserName,
														Status = user.Status
													};
		if (queryable == null)
		{
			return NotFound();
		}
		return View(await queryable.SingleOrDefaultAsync());
	}

	[HttpPost]
	[ActionName("Delete")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> DeleteConfirmed(string id)
	{
		ApplicationUser entity = await _context.ApplicationUser.SingleOrDefaultAsync((ApplicationUser m) => m.Id == id);
		_context.ApplicationUser.Remove(entity);
		entity = await _userManager.FindByIdAsync(id);
		await _userManager.DeleteAsync(entity);
		await _context.SaveChangesAsync();
		return RedirectToAction("Index");
	}

	private bool GetStatus(MemberStatus status)
	{
		if (status.ToString() == "Approved")
		{
			return true;
		}
		return false;
	}

	public async Task<IActionResult> ListRoles(string id)
	{
		ApplicationUser applicationUser = _context.Users.Where((ApplicationUser i) => i.Id == id).SingleOrDefault();
		UserRolesViewModel viewModel = new UserRolesViewModel
		{
			UserId = id,
			UserName = applicationUser.UserName
		};
		IQueryable<RoleViewModel> queryable = from userroles in _context.UserRoles
											  join roles in _context.Roles on userroles.RoleId equals roles.Id
											  where userroles.UserId == id
											  select new RoleViewModel
											  {
												  Id = (roles.Id ?? string.Empty),
												  RoleName = (roles.Name ?? string.Empty)
											  };
		if (queryable == null)
		{
			return NotFound();
		}
		UserRolesViewModel userRolesViewModel = viewModel;
		userRolesViewModel.RolesViewModel = await queryable.ToListAsync();
		return View(viewModel);
	}

	public IActionResult AddRole(string id)
	{
		base.ViewData["UserId"] = id;
		RolesDropDownList();
		return View();
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> AddRole(string id, IFormCollection collection)
	{
		try
		{
			if (base.ModelState.IsValid)
			{
				_ = collection["UserId"];
				ApplicationUser user = _context.Users.Where((ApplicationUser u) => u.Id == id).SingleOrDefault();
				StringValues stringValues = collection["RoleName"];
				if (await _userManager.AddToRoleAsync(user, stringValues) == null)
				{
					return NotFound();
				}
				return RedirectToAction("Index");
			}
		}
		catch (RetryLimitExceededException)
		{
			base.ModelState.AddModelError("", "Promene nisu sačuvane. Pokušajte ponovo, ako problem i dalje postoji obratite se administratoru.");
		}
		return View();
	}

	public async Task<IActionResult> DeleteRole(string id, string role)
	{
		if (id == null)
		{
			return NotFound();
		}
		UserRoleViewModel view = new UserRoleViewModel();
		IQueryable<string> source = from userroles in _context.UserRoles
									join roles in _context.Roles on userroles.RoleId equals roles.Id
									where userroles.UserId == id && userroles.RoleId == role
									select userroles.UserId;
		UserRoleViewModel userRoleViewModel = view;
		userRoleViewModel.UserId = await source.SingleOrDefaultAsync();
		IQueryable<RoleViewModel> source2 = from userroles in _context.UserRoles
											join roles in _context.Roles on userroles.RoleId equals roles.Id
											where userroles.UserId == id && userroles.RoleId == role
											select new RoleViewModel
											{
												Id = roles.Id,
												RoleName = roles.Name
											};
		userRoleViewModel = view;
		userRoleViewModel.RoleViewModel = await source2.SingleOrDefaultAsync();
		if (view == null)
		{
			return NotFound();
		}
		return View(view);
	}

	[HttpPost]
	[ActionName("DeleteRole")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> DeleteRoleConfirmed(string id, string role)
	{
		ApplicationUser user = _context.Users.Where((ApplicationUser i) => i.Id == id).SingleOrDefault();
		await _userManager.RemoveFromRoleAsync(user, role);
		return RedirectToAction("Index");
	}
}
