// gradnjapro.Controllers.TarifeController
using System.Linq;
using System.Threading.Tasks;
using gradnjapro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "UserAdmin, Korisnik, SuperAdmin")]
public class TarifeController : Controller
{
	private readonly ApplicationDbContext _context;

	public TarifeController(ApplicationDbContext context)
	{
		_context = context;
	}

	public async Task<IActionResult> Index()
	{
		return View(await _context.Tarife.ToListAsync());
	}

	public async Task<IActionResult> Details(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		Tarife tarife = await _context.Tarife.FirstOrDefaultAsync((Tarife m) => (int?)m.Id == id);
		if (tarife == null)
		{
			return NotFound();
		}
		return View(tarife);
	}

	public IActionResult Create()
	{
		return View();
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create([Bind(new string[] { "Id,Naziv,Tip,Stopa,DateCreated" })] Tarife tarife)
	{
		if (base.ModelState.IsValid)
		{
			_context.Add(tarife);
			await _context.SaveChangesAsync();
			return RedirectToAction("Index");
		}
		return View(tarife);
	}

	public async Task<IActionResult> Edit(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		Tarife tarife = await _context.Tarife.FindAsync(id);
		if (tarife == null)
		{
			return NotFound();
		}
		return View(tarife);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(int id, [Bind(new string[] { "Id,Naziv,Tip,Stopa,DateCreated" })] Tarife tarife)
	{
		if (id != tarife.Id)
		{
			return NotFound();
		}
		if (base.ModelState.IsValid)
		{
			try
			{
				_context.Update(tarife);
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!TarifeExists(tarife.Id))
				{
					return NotFound();
				}
				throw;
			}
			return RedirectToAction("Index");
		}
		return View(tarife);
	}

	public async Task<IActionResult> Delete(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		Tarife tarife = await _context.Tarife.FirstOrDefaultAsync((Tarife m) => (int?)m.Id == id);
		if (tarife == null)
		{
			return NotFound();
		}
		return View(tarife);
	}

	[HttpPost]
	[ActionName("Delete")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> DeleteConfirmed(int id)
	{
		Tarife entity = await _context.Tarife.FindAsync(id);
		_context.Tarife.Remove(entity);
		await _context.SaveChangesAsync();
		return RedirectToAction("Index");
	}

	private bool TarifeExists(int id)
	{
		return _context.Tarife.Any((Tarife e) => e.Id == id);
	}
}
