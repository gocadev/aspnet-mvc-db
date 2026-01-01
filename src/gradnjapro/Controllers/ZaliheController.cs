// gradnjapro.Controllers.ZaliheController
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using gradnjapro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "UserAdmin, Korisnik, SuperAdmin")]
public class ZaliheController : Controller
{
	private readonly ApplicationDbContext _context;

	private readonly UserManager<ApplicationUser> _userManager;

	public ZaliheController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
	{
		_context = context;
		_userManager = userManager;
	}

	public async Task<IActionResult> Index(string selectedNZ, int? selectedVZ)
	{
		List<VrstaZaliha> items = _context.VrstaZaliha.OrderBy((VrstaZaliha d) => d.Naziv).ToList();
		base.ViewBag.selectedVZ = new SelectList(items, "Id", "Naziv", selectedVZ);
		int vrstaId = selectedVZ.GetValueOrDefault();
		IQueryable<Zalihe> source = from d in _context.Zalihe.Include((Zalihe z) => z.VrstaZaliha)
			where (!selectedVZ.HasValue || d.VrstaZalihaId == (int?)vrstaId) && (selectedNZ == (string?)null || d.Naziv.Contains(selectedNZ))
			select d into z
			orderby z.Naziv descending
			select new Zalihe
			{
				Id = z.Id,
				Naziv = z.Naziv,
				Marka = z.Marka,
				Opis = z.Opis,
				JedMere = z.JedMere,
				VrstaZalihaId = z.VrstaZalihaId
			};
		return View(await source.ToListAsync());
	}

	public async Task<IActionResult> Details(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		Zalihe zalihe = await _context.Zalihe.Include((Zalihe z) => z.VrstaZaliha).FirstOrDefaultAsync((Zalihe m) => (int?)m.Id == id);
		if (zalihe == null)
		{
			return NotFound();
		}
		return View(zalihe);
	}

	public IActionResult Create()
	{
		List<SelectListItem> list = new SelectList(_context.VrstaZaliha, "Id", "Naziv").ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi vrstu zaliha",
			Value = null,
			Selected = true
		});
		base.ViewData["VrstaZalihaId"] = list;
		base.ViewData["UserId"] = _context.ApplicationUser.SingleOrDefault((ApplicationUser z) => z.Id == _userManager.GetUserId(User));
		return View();
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create([Bind(new string[] { "Id,Naziv,Marka,Opis,JedMere,Faktor,Cena,VrstaZalihaId,TipZalihaId" })] Zalihe zalihe)
	{
		if (_context.Zalihe.Where((Zalihe d) => d.Naziv == zalihe.Naziv && d.Marka == zalihe.Marka).Any())
		{
			base.ModelState.AddModelError("Naziv", "Naziv već postoji");
			base.ModelState.AddModelError("Marka", "Naziv već postoji");
		}
		if (base.ModelState.IsValid)
		{
			_context.Add(zalihe);
			await _context.SaveChangesAsync();
			return RedirectToAction("Index");
		}
		List<SelectListItem> list = new SelectList(_context.VrstaZaliha.OrderBy((VrstaZaliha d) => d.Naziv), "Id", "Naziv", zalihe.VrstaZalihaId).ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi vrstu zaliha",
			Value = null,
			Selected = true
		});
		base.ViewData["VrstaZalihaId"] = list;
		base.ViewData["UserId"] = _context.ApplicationUser.SingleOrDefault((ApplicationUser z) => z.Id == _userManager.GetUserId(User));
		return View(zalihe);
	}

	public async Task<IActionResult> Edit(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		Zalihe zalihe = await _context.Zalihe.FindAsync(id);
		if (zalihe == null)
		{
			return NotFound();
		}
		List<SelectListItem> list = new SelectList(_context.VrstaZaliha.OrderBy((VrstaZaliha d) => d.Naziv), "Id", "Naziv", zalihe.VrstaZalihaId).ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi vrstu zaliha",
			Value = null,
			Selected = true
		});
		base.ViewData["VrstaZalihaId"] = list;
		base.ViewData["UserId"] = _context.ApplicationUser.SingleOrDefault((ApplicationUser z) => z.Id == _userManager.GetUserId(User));
		return View(zalihe);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(int id, Zalihe zalihe)
	{
		if (id != zalihe.Id)
		{
			return NotFound();
		}
		if (_context.Zalihe.Where((Zalihe d) => d.Id != zalihe.Id).Any((Zalihe d) => d.Naziv == zalihe.Naziv && d.Marka == zalihe.Marka))
		{
			base.ModelState.AddModelError("Naziv", "Naziv već postoji");
			base.ModelState.AddModelError("Marka", "Naziv već postoji");
		}
		if (base.ModelState.IsValid)
		{
			try
			{
				_context.Update(zalihe);
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!ZaliheExists(zalihe.Id))
				{
					return NotFound();
				}
				throw;
			}
			return RedirectToAction("Index");
		}
		List<SelectListItem> list = new SelectList(_context.VrstaZaliha.OrderBy((VrstaZaliha d) => d.Naziv), "Id", "Naziv", zalihe.VrstaZalihaId).ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi vrstu zaliha",
			Value = null,
			Selected = true
		});
		base.ViewData["VrstaZalihaId"] = list;
		base.ViewData["UserId"] = _context.ApplicationUser.SingleOrDefault((ApplicationUser z) => z.Id == _userManager.GetUserId(User));
		return View(zalihe);
	}

	public async Task<IActionResult> Delete(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		Zalihe zalihe = await _context.Zalihe.Include((Zalihe z) => z.VrstaZaliha).FirstOrDefaultAsync((Zalihe m) => (int?)m.Id == id);
		if (zalihe == null)
		{
			return NotFound();
		}
		return View(zalihe);
	}

	[HttpPost]
	[ActionName("Delete")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> DeleteConfirmed(int id)
	{
		Zalihe entity = await _context.Zalihe.FindAsync(id);
		_context.Zalihe.Remove(entity);
		await _context.SaveChangesAsync();
		return RedirectToAction("Index");
	}

	private bool ZaliheExists(int id)
	{
		return _context.Zalihe.Any((Zalihe e) => e.Id == id);
	}

	[HttpPost]
	[ActionName("Copy")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Copy(int id)
	{
		try
		{
			using (new ApplicationDbContext())
			{
				IQueryable<Zalihe> source = from d in _context.Zalihe
					where d.Id == id
					select d into z
					select new Zalihe
					{
						Naziv = z.Naziv,
						Marka = "",
						Opis = z.Opis,
						JedMere = z.JedMere,
						Cena = z.Cena,
						VrstaZalihaId = z.VrstaZalihaId
					};
				Zalihe zz = new Zalihe
				{
					Naziv = source.SingleOrDefault().Naziv,
					Marka = source.SingleOrDefault().Marka,
					Opis = source.SingleOrDefault().Opis,
					JedMere = source.SingleOrDefault().JedMere,
					Cena = source.SingleOrDefault().Cena,
					VrstaZalihaId = source.SingleOrDefault().VrstaZalihaId
				};
				_context.Zalihe.Add(zz);
				await _context.SaveChangesAsync();
				return RedirectToAction("Edit", new
				{
					id = zz.Id
				});
			}
		}
		catch
		{
			return RedirectToAction("Index");
		}
	}
}
