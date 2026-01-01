// gradnjapro.Controllers.VrsteDokumentaController
using System.Linq;
using System.Threading.Tasks;
using gradnjapro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "UserAdmin, Korisnik, SuperAdmin")]
public class VrsteDokumentaController : Controller
{
	private readonly ApplicationDbContext _context;

	public VrsteDokumentaController(ApplicationDbContext context)
	{
		_context = context;
	}

	public async Task<IActionResult> Index()
	{
		return View(await _context.VrstaDokumenta.ToListAsync());
	}

	public async Task<IActionResult> Details(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		VrstaDokumenta vrstaDokumenta = await _context.VrstaDokumenta.FirstOrDefaultAsync((VrstaDokumenta m) => (int?)m.Id == id);
		if (vrstaDokumenta == null)
		{
			return NotFound();
		}
		return View(vrstaDokumenta);
	}

	public IActionResult Create()
	{
		return View();
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create([Bind(new string[] { "Id,Naziv,Skracenica,Stanje,Cena" })] VrstaDokumenta vrstaDokumenta)
	{
		if (base.ModelState.IsValid)
		{
			IQueryable<VrstaDokumenta> source = _context.VrstaDokumenta.Where((VrstaDokumenta d) => d.Naziv == vrstaDokumenta.Naziv);
			if (source.Any())
			{
				base.ModelState.AddModelError("Naziv", "Vrsta dokumenta sa unetim nazivom postoji");
				return View(vrstaDokumenta);
			}
			_context.Add(vrstaDokumenta);
			await _context.SaveChangesAsync();
			return RedirectToAction("Index");
		}
		return View(vrstaDokumenta);
	}

	public async Task<IActionResult> Edit(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		VrstaDokumenta vrstaDokumenta = await _context.VrstaDokumenta.FindAsync(id);
		if (vrstaDokumenta == null)
		{
			return NotFound();
		}
		return View(vrstaDokumenta);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(int id, [Bind(new string[] { "Id,Naziv,Skracenica,Stanje,Cena" })] VrstaDokumenta vrstaDokumenta)
	{
		if (id != vrstaDokumenta.Id)
		{
			return NotFound();
		}
		if (base.ModelState.IsValid)
		{
			try
			{
				IQueryable<VrstaDokumenta> source = _context.VrstaDokumenta.Where((VrstaDokumenta d) => d.Naziv == vrstaDokumenta.Naziv);
				if (source.Any())
				{
					base.ModelState.AddModelError("Naziv", "Vrsta dokumenta sa unetim nazivom postoji");
					return View(vrstaDokumenta);
				}
				_context.Update(vrstaDokumenta);
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!VrstaDokumentaExists(vrstaDokumenta.Id))
				{
					return NotFound();
				}
				throw;
			}
			return RedirectToAction("Index");
		}
		return View(vrstaDokumenta);
	}

	public async Task<IActionResult> Delete(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		VrstaDokumenta vrstaDokumenta = await _context.VrstaDokumenta.FirstOrDefaultAsync((VrstaDokumenta m) => (int?)m.Id == id);
		if (vrstaDokumenta == null)
		{
			return NotFound();
		}
		return View(vrstaDokumenta);
	}

	[HttpPost]
	[ActionName("Delete")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> DeleteConfirmed(int id)
	{
		IQueryable<Dokument> source = _context.Dokument.Where((Dokument d) => d.VrstaDokumentaId == id);
		if (source.Any())
		{
			return CustomErrorMessage("Ne možete izbrisatu vrstu dokumenta zato što postoje dokumenti", "Index");
		}
		VrstaDokumenta entity = await _context.VrstaDokumenta.FindAsync(id);
		_context.VrstaDokumenta.Remove(entity);
		await _context.SaveChangesAsync();
		return RedirectToAction("Index");
	}

	private bool VrstaDokumentaExists(int id)
	{
		return _context.VrstaDokumenta.Any((VrstaDokumenta e) => e.Id == id);
	}

	public IActionResult CustomErrorMessage(string e, string url, string c = "VrsteDokumenta")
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
