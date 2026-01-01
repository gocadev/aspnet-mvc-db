using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using gradnjapro.Models;
using gradnjapro.Models.RecepturaViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

[Authorize(Roles = "UserAdmin, Korisnik, SuperAdmin")]
public class ReceptureController : Controller
{
	private readonly ApplicationDbContext _context;

	private readonly UserManager<ApplicationUser> _userManager;

	private readonly IWebHostEnvironment _env;

	public ReceptureController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
	{
		_context = context;
		_userManager = userManager;
		_env = env;
	}

	public async Task<IActionResult> Index()
	{
		IQueryable<RecepturaView> source = from recepture in _context.Receptura.Include((Receptura d) => d.Zalihe)
										   select new RecepturaView
										   {
											   Id = recepture.Id,
											   ProizvodId = recepture.ProizvodId,
											   DateDoc = recepture.DateDoc,
											   Zalihe = recepture.Zalihe,
											   Naziv = string.Concat(string.Concat(string.Concat((_context.VrstaZaliha.FirstOrDefault((VrstaZaliha d) => d.Id == recepture.ProizvodId).Naziv ?? string.Empty) + " ", recepture.Zalihe.Naziv), " "), recepture.Zalihe.Marka ?? string.Empty),
											   Opis = recepture.Opis
										   };
		return View(await source.ToListAsync());
	}

	public async Task<IActionResult> Details(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		RecepturaStavkeViewModel viewModel = new RecepturaStavkeViewModel();
		IQueryable<RecepturaView> queryable = from s in _context.Receptura
											  where (int?)s.Id == id
											  select new RecepturaView
											  {
												  Id = s.Id,
												  ProizvodId = s.ProizvodId,
												  DateDoc = s.DateDoc,
												  Zalihe = s.Zalihe,
												  Naziv = string.Concat(string.Concat(string.Concat((_context.VrstaZaliha.FirstOrDefault((VrstaZaliha d) => d.Id == s.ProizvodId).Naziv ?? string.Empty) + " ", s.Zalihe.Naziv), " "), s.Zalihe.Marka ?? string.Empty),
												  Opis = s.Opis
											  };
		if (queryable == null)
		{
			return RedirectToAction("Index");
		}
		IQueryable<RecepturaStavkaView> recepturaStavke = from ss in _context.RecepturaStavka
														  join z in _context.Zalihe on ss.MaterijalId equals z.Id
														  where (int?)ss.RecepturaId == id
														  select new RecepturaStavkaView
														  {
															  RecepturaId = ss.RecepturaId,
															  Id = ss.Id,
															  Stavka = ss.Stavka,
															  Zalihe = ss.Zalihe,
															  MaterijalId = ss.MaterijalId,
															  Naziv = string.Concat(string.Concat(string.Concat((_context.VrstaZaliha.FirstOrDefault((VrstaZaliha d) => d.Id == ss.MaterijalId).Naziv ?? string.Empty) + " ", z.Naziv), " "), z.Marka ?? string.Empty),
															  JedMere = ss.JedMere,
															  Kolicina = ss.Kolicina,
															  Skart = ss.Skart,
															  IznosSkarta = ss.Kolicina * (ss.Skart / 100.0),
															  NominalnaKolicina = ss.Kolicina * (1.0 - ss.Skart / 100.0)
														  };
		if (recepturaStavke == null)
		{
			return NotFound();
		}
		RecepturaStavkeViewModel recepturaStavkeViewModel = viewModel;
		recepturaStavkeViewModel.RecepturaView = await queryable.SingleOrDefaultAsync();
		recepturaStavkeViewModel = viewModel;
		recepturaStavkeViewModel.ReceptureStavkaView = await recepturaStavke.ToListAsync();
		if (viewModel == null)
		{
			return NotFound();
		}
		return View(viewModel);
	}

	public IActionResult Create()
	{
		List<SelectListItem> list = new SelectList(from d in _context.Zalihe
												   join vz in _context.VrstaZaliha on d.VrstaZalihaId equals vz.Id
												   where vz.Naziv.Contains("proizvod")
												   orderby d.Naziv
												   select new
												   {
													   Id = d.Id,
													   Naziv = string.Concat(string.Concat(string.Concat((d.VrstaZaliha.Naziv ?? string.Empty) + " ", d.Naziv), " "), d.Marka ?? string.Empty)
												   }, "Id", "Naziv").ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi stavku",
			Value = null,
			Selected = true
		});
		base.ViewData["ProizvodId"] = list;
		list = new SelectList(from d in _context.Zalihe
							  join vz in _context.VrstaZaliha on d.VrstaZalihaId equals vz.Id
							  where vz.Naziv.Contains("materijal") || vz.Naziv.Contains("sirovine")
							  orderby d.Naziv
							  select new
							  {
								  Id = d.Id,
								  Naziv = string.Concat(string.Concat(string.Concat((d.VrstaZaliha.Naziv ?? string.Empty) + " ", d.Naziv), " "), d.Marka ?? string.Empty)
							  }, "Id", "Naziv").ToList();
		base.ViewData["MaterijalId"] = list;
		base.ViewData["UserId"] = _userManager.GetUserId(base.User);
		return View();
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(RecepturaStavkeViewModel model)
	{
		_ = 1;
		try
		{
			model.RecepturaView.DateDoc = DateTime.Today;
			model.RecepturaView.UserId = _userManager.GetUserId(base.User);
			if (model.RecepturaView.ProizvodId == 0)
			{
				return CustomErrorMessage("Izaberite proizvod", "Create");
			}
			using (new ApplicationDbContext())
			{
				Receptura receptura = new Receptura
				{
					DateDoc = model.RecepturaView.DateDoc,
					ProizvodId = model.RecepturaView.ProizvodId,
					Opis = model.RecepturaView.Opis,
					Status = StatusDokumenta.Otvoren,
					UserId = model.RecepturaView.UserId
				};
				_context.Receptura.Add(receptura);
				await _context.SaveChangesAsync();
				int id = receptura.Id;
				if (model.ReceptureStavkaView != null)
				{
					int num = 0;
					foreach (RecepturaStavkaView item in model.ReceptureStavkaView)
					{
						if (item.MaterijalId != 0)
						{
							num++;
							item.RecepturaId = id;
							_context.RecepturaStavka.Add(new RecepturaStavka
							{
								RecepturaId = item.RecepturaId,
								Stavka = num,
								MaterijalId = item.MaterijalId,
								JedMere = item.JedMere,
								Kolicina = item.Kolicina,
								Skart = item.Skart
							});
						}
					}
					if (num <= 0)
					{
						base.ModelState.AddModelError(string.Empty, "Unesite stavke");
						base.ModelState.AddModelError("model.ReceptureStavkaView[" + num + "].MaterijalId", "Unesite materijal");
						_context.Receptura.Remove(receptura);
					}
					await _context.SaveChangesAsync();
				}
				return RedirectToAction("Edit", new
				{
					id = receptura.Id
				});
			}
		}
		catch (RetryLimitExceededException)
		{
			base.ModelState.AddModelError(string.Empty, "Promene nisu sačuvane. Pokušajte ponovo, ako problem i dalje postoji obratite se administratoru.");
		}
		SelectList selectList = new SelectList(from d in _context.Zalihe.ToList()
											   orderby d.Naziv
											   select new
											   {
												   Id = d.Id,
												   Naziv = (d.VrstaZaliha.Naziv.DefaultIfEmpty() ?? string.Empty)?.ToString() + " " + d.Naziv + " " + (d.Marka ?? string.Empty)
											   }, "Id", "Naziv");
		selectList.Append(new SelectListItem
		{
			Text = "Izaberi stavku",
			Value = "0"
		});
		base.ViewData["ProizvodId"] = selectList;
		base.ViewData["MaterijalId"] = selectList;
		base.ViewData["UserId"] = _userManager.GetUserId(base.User).FirstOrDefault();
		return View(model);
	}

	public async Task<IActionResult> Edit(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		RecepturaStavkeViewModel model = new RecepturaStavkeViewModel();
		IQueryable<RecepturaView> source = from receptura in _context.Receptura.Where((Receptura d) => (int?)d.Id == id).Include((Receptura d) => d.Zalihe).Include((Receptura d) => d.ApplicationUser)
										   select new RecepturaView
										   {
											   Id = receptura.Id,
											   ProizvodId = receptura.ProizvodId,
											   DateDoc = receptura.DateDoc,
											   Zalihe = receptura.Zalihe,
											   Naziv = string.Concat(string.Concat(string.Concat((_context.VrstaZaliha.FirstOrDefault((VrstaZaliha d) => d.Id == receptura.ProizvodId).Naziv ?? string.Empty) + " ", receptura.Zalihe.Naziv), " "), receptura.Zalihe.Marka ?? string.Empty),
											   Opis = receptura.Opis,
											   Status = receptura.Status,
											   UserId = receptura.UserId
										   };
		IQueryable<RecepturaStavkaView> recepturaStavke = from stavke in _context.RecepturaStavka.Where((RecepturaStavka d) => (int?)d.RecepturaId == id).Include((RecepturaStavka d) => d.Zalihe)
														  select new RecepturaStavkaView
														  {
															  Id = stavke.Id,
															  Stavka = stavke.Stavka,
															  MaterijalId = stavke.MaterijalId,
															  Zalihe = stavke.Zalihe,
															  Naziv = string.Concat(string.Concat(string.Concat((_context.VrstaZaliha.FirstOrDefault((VrstaZaliha d) => d.Id == stavke.MaterijalId).Naziv ?? string.Empty) + " ", stavke.Zalihe.Naziv), " "), stavke.Zalihe.Marka ?? string.Empty),
															  Kolicina = stavke.Kolicina,
															  JedMere = stavke.JedMere,
															  Skart = stavke.Skart,
															  IznosSkarta = stavke.Kolicina * (stavke.Skart / 100.0),
															  NominalnaKolicina = stavke.Kolicina * (1.0 - stavke.Skart / 100.0),
															  RecepturaId = stavke.RecepturaId
														  };
		RecepturaStavkeViewModel recepturaStavkeViewModel = model;
		recepturaStavkeViewModel.RecepturaView = await source.FirstAsync();
		recepturaStavkeViewModel = model;
		recepturaStavkeViewModel.ReceptureStavkaView = await recepturaStavke.ToListAsync();
		for (int i = model.ReceptureStavkaView.Count; i < 10; i++)
		{
			model.ReceptureStavkaView.Add(new RecepturaStavkaView());
		}
		if (model == null)
		{
			return NotFound();
		}
		List<SelectListItem> list = new SelectList(from d in _context.Zalihe.ToList()
												   orderby (GetVrstaZaliha(d.Id) ?? string.Empty) + " " + d.Naziv + " " + (d.Marka ?? string.Empty)
												   select new
												   {
													   Id = d.Id,
													   Naziv = (GetVrstaZaliha(d.Id) ?? string.Empty) + " " + d.Naziv + " " + (d.Marka ?? string.Empty)
												   }, "Id", "Naziv").ToList();
		list.Insert(0, new SelectListItem
		{
			Selected = true,
			Text = string.Empty,
			Value = string.Empty
		});
		base.ViewData["ProizvodId"] = list;
		base.ViewData["MaterijalId"] = list;
		base.ViewData["DateDoc"] = DateTime.Today.ToString("dd/MM/yyyy");
		return View(model);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(int id, RecepturaStavkeViewModel model)
	{
		if (id != model.RecepturaView.Id)
		{
			return NotFound();
		}
		base.ModelState.Clear();
		if (base.ModelState.IsValid)
		{
			if (model.RecepturaView.ProizvodId == 0)
			{
				return CustomErrorMessage("Izaberite proizvod", "Edit");
			}
			if (model.ReceptureStavkaView.Count == 0)
			{
				return CustomErrorMessage("Ne možete kreirati dokument bez stavki", "Edit");
			}
			ProizvodniNalog proizvodniNalog = _context.ProizvodniNalog.FirstOrDefault((ProizvodniNalog d) => d.RecepturaId == (int?)id);
			if (proizvodniNalog != null)
			{
				return CustomErrorMessage("Ne možete menjati recepturu koja je uneta u proizvodnom nalogu", "Index");
			}
			try
			{
				Receptura receptura = _context.Receptura.FirstOrDefault((Receptura d) => d.Id == id);
				receptura.ProizvodId = model.RecepturaView.ProizvodId;
				receptura.Opis = model.RecepturaView.Opis;
				receptura.DateDoc = model.RecepturaView.DateDoc;
				IList<RecepturaStavka> list = _context.RecepturaStavka.Where((RecepturaStavka d) => d.RecepturaId == id).ToList();
				if (model.ReceptureStavkaView.Any())
				{
					if (list.Count() > 0)
					{
						for (int i = 0; i < list.Count(); i++)
						{
							list[i].RecepturaId = id;
							list[i].Stavka = i + 1;
							list[i].MaterijalId = model.ReceptureStavkaView[i].MaterijalId;
							list[i].Kolicina = model.ReceptureStavkaView[i].Kolicina;
							list[i].JedMere = model.ReceptureStavkaView[i].JedMere;
							list[i].Skart = model.ReceptureStavkaView[i].Skart;
						}
					}
					for (int i = list.Count(); i < model.ReceptureStavkaView.Count(); i++)
					{
						if (model.ReceptureStavkaView[i].MaterijalId != 0)
						{
							_context.RecepturaStavka.Add(new RecepturaStavka
							{
								RecepturaId = model.ReceptureStavkaView[i].RecepturaId,
								Stavka = i + 1,
								MaterijalId = model.ReceptureStavkaView[i].MaterijalId,
								Kolicina = model.ReceptureStavkaView[i].Kolicina,
								JedMere = model.ReceptureStavkaView[i].JedMere,
								Skart = model.ReceptureStavkaView[i].Skart
							});
						}
					}
					await _context.SaveChangesAsync();
					return RedirectToAction("Edit", new { id });
				}
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!RecepturaExists(model.RecepturaView.Id))
				{
					return NotFound();
				}
				throw;
			}
			return RedirectToAction("Edit", new { id });
		}
		base.ViewData["ProizvodId"] = new SelectList(from d in _context.Zalihe.ToList()
													 orderby (d.VrstaZaliha.Naziv ?? string.Empty) + " " + d.Naziv + " " + (d.Marka ?? string.Empty)
													 select new
													 {
														 Id = d.Id,
														 Naziv = (d.VrstaZaliha.Naziv ?? string.Empty) + " " + d.Naziv + " " + (d.Marka ?? string.Empty)
													 }, "Id", "Naziv", model.RecepturaView.ProizvodId);
		base.ViewData["MaterijalId"] = new SelectList(from d in _context.Zalihe.ToList()
													  orderby (d.VrstaZaliha.Naziv ?? string.Empty) + " " + d.Naziv + " " + (d.Marka ?? string.Empty)
													  select new
													  {
														  Id = d.Id,
														  Naziv = (d.VrstaZaliha.Naziv ?? string.Empty) + " " + d.Naziv + " " + (d.Marka ?? string.Empty)
													  }, "Id", "Naziv", model.ReceptureStavkaView.FirstOrDefault().MaterijalId);
		return RedirectToAction("Edit", new { id });
	}

	public async Task<IActionResult> Delete(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		IQueryable<int> source = from pn in _context.ProizvodniNalog
								 where pn.RecepturaId == id
								 select pn.Id;
		if (source.Any())
		{
			base.ModelState.AddModelError(string.Empty, "Ne možete obrisati recepturu zato što je koristite u proizvodnom nalogu");
		}
		new RecepturaView();
		IQueryable<RecepturaView> queryable = from receptura in _context.Receptura
											  where (int?)receptura.Id == id
											  select new RecepturaView
											  {
												  Id = receptura.Id,
												  DateDoc = receptura.DateDoc,
												  ProizvodId = receptura.ProizvodId,
												  Naziv = receptura.Zalihe.Naziv,
												  Opis = receptura.Opis
											  };
		if (queryable == null)
		{
			return RedirectToAction("Index");
		}
		return View(await queryable.FirstAsync());
	}

	[HttpPost]
	[ActionName("Delete")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> DeleteConfirmed(int id)
	{
		IQueryable<int> source = from pn in _context.ProizvodniNalog
								 where pn.RecepturaId == (int?)id
								 select pn.Id;
		if (source.Any())
		{
			return CustomErrorMessage("Ne možete obrisati recepturu zato što je koristite u proizvodnom nalogu", "Index");
		}
		Receptura receptura = await _context.Receptura.FindAsync(id);
		if (receptura == null)
		{
			return NotFound();
		}
		IQueryable<RecepturaStavka> queryable = _context.RecepturaStavka.Where((RecepturaStavka d) => d.RecepturaId == id);
		if (queryable == null)
		{
			return NotFound();
		}
		foreach (RecepturaStavka item in queryable)
		{
			_context.RecepturaStavka.Remove(item);
		}
		_context.Receptura.Remove(receptura);
		await _context.SaveChangesAsync();
		return RedirectToAction("Index");
	}

	[HttpPost]
	[ActionName("DeleteItem")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> DeleteItem(int id, int stavka)
	{
		RecepturaStavka recepturaStavka = await _context.RecepturaStavka.Where((RecepturaStavka d) => d.Stavka == stavka && d.RecepturaId == id).FirstAsync();
		if (recepturaStavka != null)
		{
			_context.RecepturaStavka.Remove(recepturaStavka);
			await _context.SaveChangesAsync();
		}
		List<RecepturaStavka> list = await _context.RecepturaStavka.Where((RecepturaStavka d) => d.RecepturaId == id).ToListAsync();
		if (list.Any())
		{
			int num = 0;
			foreach (RecepturaStavka item in list)
			{
				num = (item.Stavka = num + 1);
			}
			_context.RecepturaStavka.UpdateRange(list);
		}
		await _context.SaveChangesAsync();
		return RedirectToAction("Edit", new { id });
	}

	public async Task<IActionResult> Final(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		RecepturaStavkeViewModel model = new RecepturaStavkeViewModel();
		IQueryable<RecepturaView> source = from recepture in _context.Receptura
										   where (int?)recepture.Id == id
										   select new RecepturaView
										   {
											   Id = recepture.Id,
											   DateDoc = recepture.DateDoc,
											   ProizvodId = recepture.ProizvodId,
											   Naziv = recepture.Zalihe.Naziv,
											   Status = recepture.Status,
											   Opis = recepture.Opis,
											   UserId = recepture.UserId
										   };
		if (!source.Any())
		{
			return CustomErrorMessage("Nema podataka za prikaz", "Index");
		}
		RecepturaStavkeViewModel recepturaStavkeViewModel = model;
		recepturaStavkeViewModel.RecepturaView = await source.SingleOrDefaultAsync();
		IQueryable<RecepturaStavkaView> source2 = from stavke in _context.RecepturaStavka
												  where (int?)stavke.RecepturaId == id
												  select new RecepturaStavkaView
												  {
													  Id = stavke.Id,
													  Stavka = stavke.Stavka,
													  RecepturaId = stavke.Id,
													  MaterijalId = stavke.MaterijalId,
													  Naziv = stavke.Zalihe.Naziv,
													  Kolicina = stavke.Kolicina,
													  JedMere = stavke.JedMere,
													  Skart = stavke.Skart
												  };
		if (!source2.Any())
		{
			return CustomErrorMessage("Nema podataka za prikaz", "Index");
		}
		recepturaStavkeViewModel = model;
		recepturaStavkeViewModel.ReceptureStavkaView = await source2.ToListAsync();
		if (model == null)
		{
			return NotFound();
		}
		return View(model);
	}

	[HttpPost]
	[ActionName("Final")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> FinalVersion(int id)
	{
		Receptura receptura = _context.Receptura.Where((Receptura d) => d.Id == id).SingleOrDefault();
		if (receptura == null)
		{
			return NotFound();
		}
		if (receptura.Status == StatusDokumenta.Zatvoren)
		{
			return RedirectToAction("Index");
		}
		List<RecepturaStavka> source = _context.RecepturaStavka.Where((RecepturaStavka d) => d.RecepturaId == id).ToList();
		if (!source.Any())
		{
			return CustomErrorMessage("Ne možete zatvoriti dokument koji nema stavke", "Index");
		}
		receptura.Status = StatusDokumenta.Zatvoren;
		await _context.SaveChangesAsync();
		return RedirectToAction("Index");
	}

	private bool RecepturaExists(int id)
	{
		return _context.Receptura.Any((Receptura e) => e.Id == id);
	}

	public IActionResult CustomErrorMessage(string e, string url, string c = "Recepture")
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

	public IActionResult CustomError(string error, string returnUrl, string controller)
	{
		base.ViewData["ErrorMessage"] = error;
		base.ViewData["returnUrl"] = returnUrl;
		base.ViewData["controller"] = controller;
		return View();
	}

	[AcceptVerbs(new string[] { })]
	public IActionResult GetItems(int idZalihe)
	{
		Zalihe zalihe = _context.Zalihe.Where((Zalihe z) => z.Id == idZalihe).SingleOrDefault();
		RecepturaStavkaView data = new RecepturaStavkaView
		{
			JedMere = zalihe.JedMere
		};
		return Json(data);
	}

	[AcceptVerbs(new string[] { })]
	public IActionResult GetItemsValues(double kolicina, double skart)
	{
		RecepturaStavkaView data = new RecepturaStavkaView
		{
			IznosSkarta = kolicina * (skart / 100.0),
			NominalnaKolicina = kolicina * (1.0 - skart / 100.0)
		};
		return Json(data);
	}

	public string GetVrstaZaliha(int zaliheId)
	{
		int id = _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == zaliheId).VrstaZalihaId.GetValueOrDefault();
		return _context.VrstaZaliha.FirstOrDefault((VrstaZaliha d) => d.Id == id).Naziv;
	}
}

