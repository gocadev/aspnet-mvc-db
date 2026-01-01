// gradnjapro.Controllers.VozilaController
using System.Linq;
using System.Threading.Tasks;
using gradnjapro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "UserAdmin, Korisnik, SuperAdmin")]
public class VozilaController : Controller
{
	private readonly ApplicationDbContext _context;

	public VozilaController(ApplicationDbContext context)
	{
		_context = context;
	}

	public async Task<IActionResult> Index()
	{
		return View(await _context.Vozila.ToListAsync());
	}

	public async Task<IActionResult> Details(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		Vozilo vozilo = await _context.Vozila.FirstOrDefaultAsync((Vozilo m) => (int?)m.Id == id);
		if (vozilo == null)
		{
			return NotFound();
		}
		return View(vozilo);
	}

	public IActionResult Create()
	{
		return View();
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create([Bind(new string[] { "Id,Naziv,Tip,Opis,RegBroj" })] Vozilo vozilo)
	{
		if (base.ModelState.IsValid)
		{
			IQueryable<Vozilo> source = _context.Vozila.Where((Vozilo d) => d.RegBroj.ToLower() == vozilo.RegBroj.ToLower());
			if (source.Any())
			{
				base.ModelState.AddModelError("RegBroj", "Unetei reg broj postoji");
				return View(vozilo);
			}
			_context.Add(vozilo);
			await _context.SaveChangesAsync();
			return RedirectToAction("Index");
		}
		return View(vozilo);
	}

	public async Task<IActionResult> Edit(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		Vozilo vozilo = await _context.Vozila.FindAsync(id);
		if (vozilo == null)
		{
			return NotFound();
		}
		return View(vozilo);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(int id, [Bind(new string[] { "Id,Naziv,Tip,Opis,RegBroj" })] Vozilo vozilo)
	{
		if (id != vozilo.Id)
		{
			return NotFound();
		}
		if (base.ModelState.IsValid)
		{
			try
			{
				IQueryable<Vozilo> source = _context.Vozila.Where((Vozilo d) => d.RegBroj.ToLower() == vozilo.RegBroj.ToLower());
				if (source.Any())
				{
					base.ModelState.AddModelError("RegBroj", "Unetei reg broj postoji");
					return View(vozilo);
				}
				_context.Update(vozilo);
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!VoziloExists(vozilo.Id))
				{
					return NotFound();
				}
				throw;
			}
			return RedirectToAction("Index");
		}
		return View(vozilo);
	}

	public async Task<IActionResult> Delete(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		Vozilo vozilo = await _context.Vozila.FirstOrDefaultAsync((Vozilo m) => (int?)m.Id == id);
		if (vozilo == null)
		{
			return NotFound();
		}
		return View(vozilo);
	}

	[HttpPost]
	[ActionName("Delete")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> DeleteConfirmed(int id)
	{
		if (await _context.Dokument.Where((Dokument d) => d.VoziloId == (int?)id).FirstAsync() != null)
		{
			return CustomErrorMessage("Ne možete izbrisatu vozilo zato što postoji u dokumentima", "Index");
		}
		Vozilo entity = await _context.Vozila.FindAsync(id);
		_context.Vozila.Remove(entity);
		await _context.SaveChangesAsync();
		return RedirectToAction("Index");
	}

	private bool VoziloExists(int id)
	{
		return _context.Vozila.Any((Vozilo e) => e.Id == id);
	}

	public IActionResult CustomErrorMessage(string e, string url, string c = "Vozila")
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
