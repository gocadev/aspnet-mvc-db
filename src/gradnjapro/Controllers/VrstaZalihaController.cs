// gradnjapro.Controllers.VrstaZalihaController
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using gradnjapro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "UserAdmin, Korisnik, SuperAdmin")]
public class VrstaZalihaController : Controller
{
	private readonly ApplicationDbContext _context;

	public VrstaZalihaController(ApplicationDbContext context)
	{
		_context = context;
	}

	public async Task<IActionResult> Index()
	{
		Task<List<VrstaZaliha>> task = _context.VrstaZaliha.ToListAsync();
		return View(await task);
	}

	public async Task<IActionResult> Details(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		VrstaZaliha vrstaZaliha = await _context.VrstaZaliha.FirstOrDefaultAsync((VrstaZaliha m) => (int?)m.Id == id);
		if (vrstaZaliha == null)
		{
			return NotFound();
		}
		return View(vrstaZaliha);
	}

	public IActionResult Create()
	{
		return View();
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create([Bind(new string[] { "Id,Naziv,Opis" })] VrstaZaliha vrstaZaliha)
	{
		if (base.ModelState.IsValid)
		{
			IQueryable<VrstaZaliha> source = _context.VrstaZaliha.Where((VrstaZaliha d) => d.Naziv.ToLower() == vrstaZaliha.Naziv.ToLower());
			if (source.Any())
			{
				base.ModelState.AddModelError("Naziv", "Vrsta zaliha sa unetim nazivom postoji");
				return View(vrstaZaliha);
			}
			_context.Add(vrstaZaliha);
			await _context.SaveChangesAsync();
			return RedirectToAction("Index");
		}
		return View(vrstaZaliha);
	}

	public async Task<IActionResult> Edit(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		VrstaZaliha vrstaZaliha = await _context.VrstaZaliha.FindAsync(id);
		if (vrstaZaliha == null)
		{
			return NotFound();
		}
		return View(vrstaZaliha);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(int id, [Bind(new string[] { "Id,Naziv,Opis,PoreskaStopa" })] VrstaZaliha vrstaZaliha)
	{
		if (id != vrstaZaliha.Id)
		{
			return NotFound();
		}
		if (base.ModelState.IsValid)
		{
			try
			{
				IQueryable<VrstaZaliha> source = _context.VrstaZaliha.Where((VrstaZaliha d) => d.Naziv.ToLower() == vrstaZaliha.Naziv.ToLower() && d.Id != id);
				if (source.Any())
				{
					base.ModelState.AddModelError("Naziv", "Vrsta zaliha sa unetim nazivom postoji");
					return View(vrstaZaliha);
				}
				_context.Update(vrstaZaliha);
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!VrstaZalihaExists(vrstaZaliha.Id))
				{
					return NotFound();
				}
				throw;
			}
			return RedirectToAction("Index");
		}
		return View(vrstaZaliha);
	}

	public async Task<IActionResult> Delete(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		VrstaZaliha vrstaZaliha = await _context.VrstaZaliha.FirstOrDefaultAsync((VrstaZaliha m) => (int?)m.Id == id);
		if (vrstaZaliha == null)
		{
			return NotFound();
		}
		return View(vrstaZaliha);
	}

	[HttpPost]
	[ActionName("Delete")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> DeleteConfirmed(int id)
	{
		IQueryable<Zalihe> source = _context.Zalihe.Where((Zalihe d) => d.VrstaZalihaId == (int?)id);
		if (source.Any())
		{
			return CustomErrorMessage("Ne možete izbrisatu vrstu zaliha zato što postoje u evidenciji zaliha", "Index");
		}
		VrstaZaliha entity = await _context.VrstaZaliha.FindAsync(id);
		_context.VrstaZaliha.Remove(entity);
		await _context.SaveChangesAsync();
		return RedirectToAction("Index");
	}

	private bool VrstaZalihaExists(int id)
	{
		return _context.VrstaZaliha.Any((VrstaZaliha e) => e.Id == id);
	}

	public IActionResult CustomErrorMessage(string e, string url, string c = "VrstaZaliha")
	{
		CustomErrorViewModel customErrorViewModel = new CustomErrorViewModel
		{
			ErrorMessage = e,
			returnUrl = url,
			controller = c
		};
		return RedirectToAction("CustomError", new
		{
			error = customErrorViewModel.ErrorMessage,
			returnUrl = customErrorViewModel.returnUrl,
			controller = customErrorViewModel.controller
		});
	}

	[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
	public IActionResult CustomError(string error, string returnUrl, string controller)
	{
		base.ViewData["ErrorMessage"] = error;
		base.ViewData["returnUrl"] = returnUrl;
		base.ViewData["controller"] = controller;
		return View("CustomError");
	}
}
