// gradnjapro.Controllers.ObjekatZaliheController
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using gradnjapro.Models;
using gradnjapro.Models.ObjekatViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

public class ObjekatZaliheController : Controller
{
	private readonly ApplicationDbContext _context;

	public ObjekatZaliheController(ApplicationDbContext context)
	{
		_context = context;
	}

	[Authorize(Roles = "UserAdmin, Korisnik")]
	public async Task<IActionResult> Index()
	{
		IQueryable<ObjekatView> source = _context.Objekat.Select((Objekat objView) => new ObjekatView
		{
			Id = objView.Id,
			Naziv = objView.Naziv,
			Tip = objView.Tip,
			VrstaCene = objView.VrstaCene
		});
		if (!source.Any())
		{
			return CustomErrorMessage("Ne postoji spisak objekta sa zalihama", "Index");
		}
		return View(await source.ToListAsync());
	}

	[Authorize(Roles = "UserAdmin, Korisnik")]
	public async Task<IActionResult> Details(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		ObjekatZaliheViews objView = new ObjekatZaliheViews();
		IQueryable<ObjekatView> source = from obj in _context.Objekat
										 where (int?)obj.Id == id
										 select new ObjekatView
										 {
											 Id = obj.Id,
											 Naziv = obj.Naziv,
											 Tip = obj.Tip,
											 VrstaCene = obj.VrstaCene
										 };
		if (!source.Any())
		{
			return CustomErrorMessage("Ne postoje traženi podaci", "Index");
		}
		IQueryable<ZaliheView> objItems = from zalihe in _context.ObjekatZalihe
										  where zalihe.ObjekatId == id
										  select new ZaliheView
										  {
											  Zalihe = zalihe.Zalihe,
											  Marka = zalihe.Zalihe.Marka,
											  ZaliheId = zalihe.ZaliheId,
											  Naziv = zalihe.Zalihe.Naziv,
											  JedMere = zalihe.Zalihe.JedMere,
											  Kolicina = zalihe.Kolicina,
											  Cena = zalihe.Cena,
											  VrstaZalihaNaziv = _context.VrstaZaliha.FirstOrDefault((VrstaZaliha d) => (int?)d.Id == zalihe.Zalihe.VrstaZalihaId).Naziv,
											  Vrednost = ((zalihe.Cena * zalihe.Kolicina == 0.0) ? 0.0 : (zalihe.Cena * zalihe.Kolicina))
										  };
		if (!objItems.Any())
		{
			return CustomErrorMessage("Ne postoje traženi podaci", "Index");
		}
		ObjekatZaliheViews objekatZaliheViews = objView;
		objekatZaliheViews.ObjekatView = await source.FirstAsync();
		objekatZaliheViews = objView;
		objekatZaliheViews.ZaliheView = await objItems.ToListAsync();
		if (objView == null)
		{
			return NotFound();
		}
		return View(objView);
	}

	[Authorize(Roles = "UserAdmin, Korisnik")]
	public IActionResult Create()
	{
		List<SelectListItem> list = new SelectList(_context.Objekat, "Id", "Naziv").ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi objekat skladištenja",
			Value = "0",
			Selected = true
		});
		base.ViewData["ObjekatId"] = list;
		list = new SelectList(_context.Zalihe, "Id", "Naziv").ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi zalihe",
			Value = "0",
			Selected = true
		});
		base.ViewData["ZaliheId"] = list;
		return View();
	}

	[Authorize(Roles = "UserAdmin, Korisnik")]
	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(ObjekatZaliheViews objekatZalihe)
	{
		if (base.ModelState.IsValid)
		{
			try
			{
				foreach (ZaliheView item in objekatZalihe.ZaliheView)
				{
					_context.ObjekatZalihe.Add(new ObjekatZalihe
					{
						ObjekatId = item.ObjekatId,
						ZaliheId = item.ZaliheId,
						Kolicina = item.Kolicina,
						Cena = item.Cena
					});
				}
				await _context.SaveChangesAsync();
				return RedirectToAction("Index");
			}
			catch (RetryLimitExceededException)
			{
				base.ModelState.AddModelError("", "Promene nisu sačuvane. Pokušajte ponovo, ako problem i dalje postoji obratite se administratoru.");
			}
		}
		base.ViewData["ObjekatId"] = new SelectList(_context.Objekat, "Id", "Naziv", objekatZalihe.ObjekatView.Id);
		base.ViewData["ZaliheId"] = new SelectList(_context.Zalihe, "Id", "JedMere", objekatZalihe.ZaliheView.SingleOrDefault().ZaliheId);
		return View(objekatZalihe);
	}

	[Authorize(Roles = "SuperAdmin")]
	public async Task<IActionResult> Edit(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		ObjekatZaliheViews view = new ObjekatZaliheViews();
		IQueryable<ObjekatView> source = from objekat in _context.ObjekatZalihe
										 join zalihe in _context.Zalihe on objekat.ZaliheId equals zalihe.Id
										 where objekat.ObjekatId == id
										 select new ObjekatView
										 {
											 Id = objekat.ObjekatId,
											 Naziv = objekat.Objekat.Naziv,
											 Tip = objekat.Objekat.Tip,
											 VrstaCene = objekat.Objekat.VrstaCene,
											 VrstaZaliha = objekat.Zalihe.VrstaZaliha
										 };
		if (!source.Any())
		{
			return RedirectToAction("Index");
		}
		IQueryable<ZaliheView> zaliheView = from objZalihe in _context.ObjekatZalihe
											where objZalihe.ObjekatId == id
											select new ZaliheView
											{
												Zalihe = objZalihe.Zalihe,
												ZaliheId = objZalihe.ZaliheId,
												Naziv = objZalihe.Zalihe.Naziv,
												Marka = objZalihe.Zalihe.Marka,
												JedMere = objZalihe.Zalihe.JedMere,
												Kolicina = objZalihe.Kolicina,
												Cena = objZalihe.Cena,
												Vrednost = objZalihe.Cena * objZalihe.Kolicina
											};
		if (!zaliheView.Any())
		{
			return RedirectToAction("Index");
		}
		ObjekatZaliheViews objekatZaliheViews = view;
		objekatZaliheViews.ObjekatView = await source.FirstAsync();
		objekatZaliheViews = view;
		objekatZaliheViews.ZaliheView = await zaliheView.ToListAsync();
		if (view == null)
		{
			return RedirectToAction("Index");
		}
		List<SelectListItem> list = new SelectList(_context.Zalihe, "Id", "Naziv").ToList();
		list.Insert(0, new SelectListItem
		{
			Selected = true,
			Text = string.Empty,
			Value = string.Empty
		});
		base.ViewData["ZaliheId"] = list;
		return View(view);
	}

	[Authorize(Roles = "SuperAdmin")]
	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(int id, ObjekatZaliheViews objekatZalihe)
	{
		if (id != objekatZalihe.ObjekatView.Id)
		{
			return NotFound();
		}
		if (base.ModelState.IsValid)
		{
			try
			{
				IQueryable<ObjekatZalihe> queryable = _context.ObjekatZalihe.Where((ObjekatZalihe d) => d.ObjekatId == (int?)id);
				foreach (ObjekatZalihe item in queryable)
				{
					item.ObjekatId = objekatZalihe.ObjekatView.Id;
					item.Kolicina = objekatZalihe.ZaliheView.First((ZaliheView d) => d.ZaliheId == item.ZaliheId).Kolicina;
					item.Cena = objekatZalihe.ZaliheView.First((ZaliheView d) => d.ZaliheId == item.ZaliheId).Cena;
				}
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!ObjekatZaliheExists(objekatZalihe.ObjekatView.Id))
				{
					return NotFound();
				}
				throw;
			}
			return RedirectToAction("Index");
		}
		base.ViewData["ObjekatId"] = new SelectList(_context.Objekat, "Id", "Naziv", objekatZalihe.ObjekatView.Id);
		base.ViewData["ZaliheId"] = new SelectList(_context.Zalihe, "Id", "Naziv", objekatZalihe.ZaliheView.SingleOrDefault().ZaliheId);
		return View(objekatZalihe);
	}

	[Authorize(Roles = "SuperAdmin")]
	public async Task<IActionResult> Delete(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		ObjekatZalihe objekatZalihe = await _context.ObjekatZalihe.Include((ObjekatZalihe o) => o.Objekat).Include((ObjekatZalihe o) => o.Zalihe).FirstOrDefaultAsync((ObjekatZalihe m) => (int?)m.Id == id);
		if (objekatZalihe == null)
		{
			return NotFound();
		}
		return View(objekatZalihe);
	}

	[Authorize(Roles = "SuperAdmin")]
	[HttpPost]
	[ActionName("Delete")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> DeleteConfirmed(int id)
	{
		ObjekatZalihe entity = await _context.ObjekatZalihe.FindAsync(id);
		_context.ObjekatZalihe.Remove(entity);
		await _context.SaveChangesAsync();
		return RedirectToAction("Index");
	}

	[Authorize(Roles = "SuperAdmin")]
	[HttpPost]
	[ActionName("DeleteItem")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> DeleteItemConfirmed(int id)
	{
		ObjekatZalihe entity = _context.ObjekatZalihe.Where((ObjekatZalihe d) => d.Id == id).FirstOrDefault();
		_context.ObjekatZalihe.Remove(entity);
		await _context.SaveChangesAsync();
		return RedirectToAction("Index");
	}

	[Authorize(Roles = "UserAdmin, Korisnik")]
	public async Task<IActionResult> DetailsStavke(int id, int oid)
	{
		KarticaView model = new KarticaView();
		IQueryable<ZaliheDokView> source = from zalihe in _context.Zalihe
										   where zalihe.Id == id
										   select new ZaliheDokView
										   {
											   ZaliheId = zalihe.Id,
											   Naziv = zalihe.Naziv,
											   Marka = zalihe.Marka
										   };
		IQueryable<ZaliheStavkaView> zaliheStavke = from dokument in _context.Dokument
													join stavke in _context.DokumentStavka on dokument.Id equals stavke.DokumentId
													join zalihe in _context.Zalihe on stavke.ZaliheId equals zalihe.Id
													join vrsta in _context.VrstaDokumenta on dokument.VrstaDokumentaId equals vrsta.Id
													where zalihe.Id == id && dokument.ObjekatId == (int?)oid && (int)vrsta.Stanje != 0 && (int)dokument.Status == 1
													orderby dokument.DateDoc
													select new ZaliheStavkaView
													{
														ZaliheId = zalihe.Id,
														VrstaDok = dokument.VrstaDokumenta.Naziv,
														BrojDok = (dokument.Broj ?? dokument.Id.ToString()),
														DateDoc = dokument.DateDoc,
														Kolicina = stavke.Kolicina,
														Cena = stavke.Cena,
														JedMere = zalihe.JedMere,
														Vrednost = stavke.Kolicina * stavke.Cena
													};
		KarticaView karticaView = model;
		karticaView.ZaliheDokView = await source.SingleAsync();
		karticaView = model;
		karticaView.ZaliheStavkeView = await zaliheStavke.ToListAsync();
		return View(model);
	}

	private bool ObjekatZaliheExists(int? id)
	{
		return _context.ObjekatZalihe.Any((ObjekatZalihe e) => (int?)e.Id == id);
	}

	[AcceptVerbs(new string[] { })]
	public IActionResult GetObjekatZaliheItem(int idZalihe)
	{
		ZaliheView zaliheView = new ZaliheView();
		Zalihe zalihe = _context.Zalihe.Where((Zalihe z) => z.Id == idZalihe).SingleOrDefault();
		zaliheView.JedMere = zalihe.JedMere;
		zaliheView.Marka = zalihe.Marka;
		return Json(zaliheView);
	}

	public IActionResult CustomErrorMessage(string e, string url, string c = "ObjekatZalihe")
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
		return View();
	}
}
