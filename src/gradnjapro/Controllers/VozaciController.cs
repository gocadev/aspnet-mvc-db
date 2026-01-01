// gradnjapro.Controllers.VozaciController
using System.Linq;
using System.Threading.Tasks;
using gradnjapro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "UserAdmin, Korisnik, SuperAdmin")]
public class VozaciController : Controller
{
	private readonly ApplicationDbContext _context;

	public VozaciController(ApplicationDbContext context)
	{
		_context = context;
	}

	public async Task<IActionResult> Index()
	{
		return View(await _context.Vozac.ToListAsync());
	}

	public async Task<IActionResult> Details(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		Vozac vozac = await _context.Vozac.FirstOrDefaultAsync((Vozac m) => (int?)m.Id == id);
		if (vozac == null)
		{
			return NotFound();
		}
		return View(vozac);
	}

	public IActionResult Create()
	{
		return View();
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create([Bind(new string[] { "Id,Ime,Prezime,LicniDokument,BrojVozackeDozvole,DatumDozvole" })] Vozac vozac)
	{
		if (base.ModelState.IsValid)
		{
			_context.Add(vozac);
			await _context.SaveChangesAsync();
			return RedirectToAction("Index");
		}
		return View(vozac);
	}

	public async Task<IActionResult> Edit(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		Vozac vozac = await _context.Vozac.FindAsync(id);
		if (vozac == null)
		{
			return NotFound();
		}
		return View(vozac);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(int id, [Bind(new string[] { "Id,Ime,Prezime,LicniDokument,BrojVozackeDozvole,DatumDozvole" })] Vozac vozac)
	{
		if (id != vozac.Id)
		{
			return NotFound();
		}
		if (base.ModelState.IsValid)
		{
			try
			{
				_context.Update(vozac);
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!VozacExists(vozac.Id))
				{
					return NotFound();
				}
				throw;
			}
			return RedirectToAction("Index");
		}
		return View(vozac);
	}

	public async Task<IActionResult> Delete(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		Vozac vozac = await _context.Vozac.FirstOrDefaultAsync((Vozac m) => (int?)m.Id == id);
		if (vozac == null)
		{
			return NotFound();
		}
		return View(vozac);
	}

	[HttpPost]
	[ActionName("Delete")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> DeleteConfirmed(int id)
	{
		Vozac entity = await _context.Vozac.FindAsync(id);
		_context.Vozac.Remove(entity);
		await _context.SaveChangesAsync();
		return RedirectToAction("Index");
	}

	private bool VozacExists(int id)
	{
		return _context.Vozac.Any((Vozac e) => e.Id == id);
	}
}
