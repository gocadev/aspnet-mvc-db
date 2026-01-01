using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using ClosedXML.Excel;
using gradnjapro.Models;
using gradnjapro.Models.ProizvodniNalogViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

[Authorize(Roles = "UserAdmin, Korisnik, SuperAdmin")]
public class ProizvodniNalogController : Controller
{
	private readonly ApplicationDbContext _context;

	private readonly UserManager<ApplicationUser> _userManager;

	private readonly IWebHostEnvironment _env;

	public bool tip;

	public ProizvodniNalogController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
	{
		_context = context;
		_userManager = userManager;
		_env = env;
	}

	public async Task<IActionResult> Index()
	{
		IQueryable<ProizvodniNalogView> source = ProizvodniNalog();
		return View(await source.ToListAsync());
	}

	private IQueryable<ProizvodniNalogView> ProizvodniNalog()
	{
		return from pn in _context.ProizvodniNalog.Include((ProizvodniNalog p) => p.ApplicationUser).Include((ProizvodniNalog p) => p.ObjekatMaterijal).Include((ProizvodniNalog p) => p.Partner)
				.Include((ProizvodniNalog p) => p.VrstaDokumenta)
				.Include((ProizvodniNalog p) => p.Zalihe)
			   orderby pn.DateDoc descending
			   select new ProizvodniNalogView
			   {
				   Id = pn.Id,
				   DateDoc = pn.DateDoc,
				   DateUpdated = pn.DateUpdated,
				   DateCreated = pn.DateCreated,
				   Opis = pn.Opis,
				   UserId = pn.UserId,
				   Status = pn.Status,
				   Zalihe = pn.Zalihe,
				   ObjekatMaterijal = pn.ObjekatMaterijal,
				   ObjekatProizvod = pn.ObjekatProizvod,
				   RecepturaId = pn.RecepturaId,
				   PartnerId = pn.PartnerId,
				   Partner = pn.Partner,
				   ProizvodId = pn.ProizvodId,
				   Kolicina = pn.Kolicina,
				   JedMere = pn.JedMere,
				   Cena = pn.Cena,
				   Vrednost = pn.Kolicina * pn.Cena,
				   ApplicationUser = pn.ApplicationUser,
				   VrstaVezniDokumentId = pn.VrstaVezniDokumentId,
				   VezniDokumentId = pn.VezniDokumentId,
				   BrojVeznogDokumenta = _context.Dokument.Where((Dokument d) => d.VrstaVezniDokumentId == (int?)_context.VrstaDokumenta.Where((VrstaDokumenta d) => d.Naziv.Contains("Proizvodni Nalog")).FirstOrDefault().Id).FirstOrDefault().Broj
			   };
	}

	private int? GetRecepturaId(int? idproizvod)
	{
		IOrderedQueryable<Receptura> source = from s in _context.Receptura
											  where (int?)s.ProizvodId == idproizvod
											  orderby s.DateDoc
											  select s;
		ParameterExpression parameterExpression = Expression.Parameter(typeof(Receptura), "s");
		IQueryable<Receptura> source2 = source.Select(Expression.Lambda<Func<Receptura, Receptura>>(Expression.MemberInit(Expression.New(typeof(Receptura))), new ParameterExpression[1] { parameterExpression }));
		return source2.LastOrDefault().Id;
	}

	public async Task<IActionResult> Details(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		ProizvodniNalogStavkeViewModel model = new ProizvodniNalogStavkeViewModel();
		IQueryable<ProizvodniNalogView> queryable = from p in _context.ProizvodniNalog
													where (int?)p.Id == id
													select new ProizvodniNalogView
													{
														Id = p.Id,
														DateDoc = p.DateDoc,
														DateUpdated = p.DateUpdated,
														DateCreated = p.DateCreated,
														Opis = p.Opis,
														UserId = p.UserId,
														Status = p.Status,
														Zalihe = p.Zalihe,
														ObjekatMaterijal = p.ObjekatMaterijal,
														ObjekatProizvod = p.ObjekatProizvod,
														RecepturaId = p.RecepturaId,
														PartnerId = p.PartnerId,
														Partner = p.Partner,
														ProizvodId = p.ProizvodId,
														Kolicina = p.Kolicina,
														Cena = p.Cena,
														JedMere = p.JedMere,
														Vrednost = p.Kolicina * p.Cena,
														VrstaDokumentaId = p.VrstaDokumentaId,
														VezniDokumentId = p.VezniDokumentId,
														BrojVeznogDokumenta = p.BrojVeznogDokumenta
													};
		if (queryable == null)
		{
			return RedirectToAction("Index");
		}
		IQueryable<ProizvodniNalogStavkeView> proizvodniNalogStavke = from stavke in _context.ProizvodniNalogStavka
																	  where stavke.ProizvodniNalogId == id
																	  select new ProizvodniNalogStavkeView
																	  {
																		  ProizvodniNalogId = stavke.ProizvodniNalogId,
																		  Id = stavke.Id,
																		  Stavka = stavke.Stavka,
																		  MaterijalId = stavke.MaterijalId,
																		  Naziv = string.Concat(string.Concat(string.Concat((_context.VrstaZaliha.FirstOrDefault((VrstaZaliha d) => d.Id == stavke.MaterijalId).Naziv ?? string.Empty) + " ", stavke.Zalihe.Naziv), " "), stavke.Zalihe.Marka ?? string.Empty),
																		  Kolicina = stavke.Kolicina,
																		  JedMere = stavke.JedMere,
																		  Cena = stavke.Cena,
																		  Vrednost = stavke.Kolicina * stavke.Cena
																	  };
		if (proizvodniNalogStavke == null)
		{
			return RedirectToAction("Index");
		}
		ProizvodniNalogStavkeViewModel proizvodniNalogStavkeViewModel = model;
		proizvodniNalogStavkeViewModel.ProizvodniNalogView = await queryable.SingleOrDefaultAsync();
		proizvodniNalogStavkeViewModel = model;
		proizvodniNalogStavkeViewModel.ProizvodniNalogStavkeView = await proizvodniNalogStavke.ToListAsync();
		return View(model);
	}

	public IActionResult Create()
	{
		List<SelectListItem> list = new SelectList(_context.Partner.OrderBy((Partner d) => d.Naziv), "Id", "Naziv").ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi poslovnog partnera",
			Value = "0",
			Selected = true
		});
		base.ViewData["PartnerId"] = list;
		list = new SelectList(from d in _context.VrstaDokumenta
							  where d.Skracenica == "N" || d.Skracenica == "NO"
							  orderby d.Naziv
							  select d, "Id", "Naziv").ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi vrstu dokumenta",
			Value = "0",
			Selected = true
		});
		base.ViewData["VrstaDokumentaId"] = list;
		list = new SelectList(from d in _context.Dokument
							  join v in _context.VrstaDokumenta on d.VrstaDokumentaId equals v.Id
							  where v.Skracenica == "N" || v.Skracenica == "NO"
							  orderby string.Concat(v.Naziv + " ", d.Id)
							  select new
							  {
								  Id = d.Id,
								  Naziv = (v.Naziv ?? string.Concat(string.Empty + " ", d.Broj) ?? string.Concat(string.Empty + " ", d.DateDoc.ToString()) ?? string.Empty)
							  }, "Id", "Naziv").ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi dokument",
			Value = null,
			Selected = true
		});
		base.ViewData["VezniDokumentId"] = list;
		list = new SelectList(from d in _context.Objekat.ToList()
							  orderby d.Naziv
							  select new { d.Id, d.Naziv }, "Id", "Naziv").ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi objekat skladištenja",
			Value = "0",
			Selected = true
		});
		base.ViewData["ObjekatMaterijalId"] = list;
		base.ViewData["ObjekatProizvodId"] = list;
		list = new SelectList(from d in _context.Receptura.ToList()
							  join z in _context.Zalihe on d.ProizvodId equals z.Id
							  join vz in _context.VrstaZaliha on z.VrstaZalihaId equals vz.Id
							  orderby (vz.Naziv ?? string.Empty) + " " + z.Naziv + " " + (z.Marka ?? string.Empty)
							  select new
							  {
								  Id = d.Id,
								  Naziv = (vz.Naziv ?? string.Empty) + " " + z.Naziv + " " + (z.Marka ?? string.Empty) + " " + d.DateDoc
							  }, "Id", "Naziv").ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi recepturu",
			Value = "0",
			Selected = true
		});
		base.ViewData["RecepturaId"] = list;
		IQueryable<string> queryable = from table in _context.ApplicationUser
									   where table.Id == _userManager.GetUserId(User)
									   orderby string.Concat(table.FirstName + " ", table.LastName)
									   select string.Concat(table.FirstName + " ", table.LastName);
		base.ViewData["UserId"] = GetUser();
		list = new SelectList(from d in _context.Zalihe.ToList()
							  join vz in _context.VrstaZaliha on d.VrstaZalihaId equals vz.Id
							  orderby (vz.Naziv ?? string.Empty) + " " + d.Naziv + " " + (d.Marka ?? string.Empty)
							  select new
							  {
								  Id = d.Id,
								  Naziv = (vz.Naziv ?? string.Empty) + " " + d.Naziv + " " + (d.Marka ?? string.Empty)
							  }, "Id", "Naziv").ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi stavku",
			Value = "0",
			Selected = true
		});
		base.ViewData["ProizvodId"] = list;
		base.ViewData["MaterijalId"] = list;
		return View();
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(ProizvodniNalogStavkeViewModel model)
	{
		base.ModelState.Clear();
		try
		{
			if (model.ProizvodniNalogView.DateDoc.ToString("dd/MM/yyyy") == "0001-01-01 00:00:00")
			{
				model.ProizvodniNalogView.DateDoc = DateTime.Today;
			}
			model.ProizvodniNalogView.UserId = _userManager.GetUserId(base.User);
			model.ProizvodniNalogView.Status = StatusDokumenta.Otvoren;
			model.ProizvodniNalogView.VrstaDokumentaId = VrstaDokumenta("PN");
			model.ProizvodniNalogView.DateCreated = DateTime.Today;
			model.ProizvodniNalogView.DateUpdated = DateTime.Today;
			model.ProizvodniNalogView.CreateDoc = false;
			if (model.ProizvodniNalogView.ObjekatProizvodId == 0)
			{
				return CustomErrorMessage("Izaberite objekat skladištenja proizvoda", "Create", "Shared");
			}
			if (model.ProizvodniNalogView.ObjekatMaterijalId == 0)
			{
				return CustomErrorMessage("Izaberite objekat skladištenja materijala", "Create", "Shared");
			}
			if (model.ProizvodniNalogView.RecepturaId == 0)
			{
				model.ProizvodniNalogView.RecepturaId = null;
			}
			if (model.ProizvodniNalogView.PartnerId == 0)
			{
				model.ProizvodniNalogView.PartnerId = null;
			}
			using (new ApplicationDbContext())
			{
				ProizvodniNalog dokument = new ProizvodniNalog
				{
					VrstaDokumentaId = model.ProizvodniNalogView.VrstaDokumentaId,
					CreateDoc = model.ProizvodniNalogView.CreateDoc,
					DateCreated = model.ProizvodniNalogView.DateCreated,
					DateUpdated = model.ProizvodniNalogView.DateUpdated,
					DateDoc = model.ProizvodniNalogView.DateDoc,
					ObjekatProizvodId = model.ProizvodniNalogView.ObjekatProizvodId,
					ObjekatMaterijalId = model.ProizvodniNalogView.ObjekatMaterijalId,
					Opis = model.ProizvodniNalogView.Opis,
					UserId = model.ProizvodniNalogView.UserId,
					Status = model.ProizvodniNalogView.Status,
					PartnerId = model.ProizvodniNalogView.PartnerId,
					RecepturaId = model.ProizvodniNalogView.RecepturaId,
					ProizvodId = model.ProizvodniNalogView.ProizvodId,
					Kolicina = model.ProizvodniNalogView.Kolicina,
					JedMere = model.ProizvodniNalogView.JedMere,
					Cena = model.ProizvodniNalogView.Cena,
					VrstaVezniDokumentId = model.ProizvodniNalogView.VrstaVezniDokumentId,
					VezniDokumentId = model.ProizvodniNalogView.VezniDokumentId
				};
				_context.ProizvodniNalog.Add(dokument);
				await _context.SaveChangesAsync();
				int id = dokument.Id;
				if (!model.ProizvodniNalogStavkeView.Any())
				{
					return CustomErrorMessage("Ne može se sačuvati dokument bez stavki", "Create", "Shared");
				}
				int i = 0;
				foreach (ProizvodniNalogStavkeView item in model.ProizvodniNalogStavkeView)
				{
					i++;
					if (item.MaterijalId != 0)
					{
						item.ProizvodniNalogId = id;
						_context.ProizvodniNalogStavka.Add(new ProizvodniNalogStavka
						{
							ProizvodniNalogId = item.ProizvodniNalogId,
							Stavka = i,
							MaterijalId = item.MaterijalId,
							Kolicina = item.Kolicina,
							JedMere = item.JedMere,
							Cena = item.Cena,
							Skart = item.Skart
						});
					}
					await _context.SaveChangesAsync();
				}
			}
			return RedirectToAction("Edit", new
			{
				id = model.ProizvodniNalogStavkeView.First().ProizvodniNalogId
			});
		}
		catch (RetryLimitExceededException)
		{
			base.ModelState.AddModelError("", "Promene nisu sačuvane. Pokušajte ponovo, ako problem i dalje postoji obratite se administratoru.");
		}
		base.ViewData["UserId"] = _context.ApplicationUser.SingleOrDefault((ApplicationUser z) => z.Id == _userManager.GetUserId(User));
		base.ViewData["ObjekatProizvodId"] = new SelectList(_context.Objekat.OrderBy((Objekat d) => d.Naziv), "Id", "Naziv", model.ProizvodniNalogView.ObjekatProizvodId);
		base.ViewData["ObjekatMaterijalId"] = new SelectList(_context.Objekat.OrderBy((Objekat d) => d.Naziv), "Id", "Naziv", model.ProizvodniNalogView.ObjekatMaterijalId);
		SelectList selectList = new SelectList(from d in _context.Zalihe.ToList()
											   orderby (d.VrstaZaliha.Naziv ?? string.Empty) + " " + d.Naziv + " " + (d.Marka ?? string.Empty)
											   select new
											   {
												   Id = d.Id,
												   Naziv = (d.VrstaZaliha.Naziv ?? string.Empty) + " " + d.Naziv + " " + (d.Marka ?? string.Empty)
											   }, "Id", "Naziv");
		selectList.Append(new SelectListItem
		{
			Text = "Unesi stavku",
			Value = "0"
		});
		base.ViewData["ProizvodId"] = selectList;
		base.ViewData["MaterijalId"] = selectList;
		selectList = new SelectList(from d in _context.VrstaDokumenta
									where d.Skracenica == "N" || d.Skracenica == "NO"
									orderby d.Naziv
									select d, "Id", "Naziv", model.ProizvodniNalogView.VrstaVezniDokumentId);
		selectList.Append(new SelectListItem
		{
			Text = "Izaberi vrstu dokumenta",
			Value = "0",
			Selected = true
		});
		base.ViewData["VrstaDokumentaId"] = selectList;
		selectList = new SelectList(from d in _context.Dokument.ToList()
									join v in _context.VrstaDokumenta on d.VrstaDokumentaId equals v.Id
									where v.Skracenica == "N" || v.Skracenica == "NO"
									orderby v.Naziv + " " + d.Id
									select new
									{
										Id = d.Id,
										Naziv = v.Naziv + " " + d.Broj + " " + d.DateDoc.ToString("dd/MM/yyyy")
									}, "Id", "Naziv");
		selectList.Append(new SelectListItem
		{
			Text = "Izaberi dokument",
			Value = "0",
			Selected = true
		});
		base.ViewData["VezniDokumentId"] = selectList;
		selectList = new SelectList(from d in _context.Receptura.ToList()
									join z in _context.Zalihe on d.ProizvodId equals z.Id
									orderby (z.VrstaZaliha.Naziv ?? string.Empty) + " " + z.Naziv + " " + (z.Marka ?? string.Empty) + " " + d.DateDoc
									select new
									{
										Id = d.Id,
										Naziv = (z.VrstaZaliha.Naziv ?? string.Empty) + " " + z.Naziv + " " + (z.Marka ?? string.Empty) + " " + d.DateDoc
									}, "Id", "Naziv");
		selectList.Append(new SelectListItem
		{
			Text = "Izaberi recepturu",
			Value = "0",
			Selected = true
		});
		base.ViewData["RecepturaId"] = selectList;
		base.ViewData["PartnerId"] = new SelectList(_context.Partner.OrderBy((Partner d) => d.Naziv), "Id", "Adresa", model.ProizvodniNalogView.PartnerId);
		return View(model);
	}

	public async Task<IActionResult> Edit(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		ProizvodniNalogStavkeViewModel model = new ProizvodniNalogStavkeViewModel();
		IQueryable<ProizvodniNalogView> source = from d in _context.ProizvodniNalog
												 where (int?)d.Id == id
												 select d into nalog
												 select new ProizvodniNalogView
												 {
													 Id = nalog.Id,
													 VrstaDokumentaId = nalog.VrstaDokumentaId,
													 CreateDoc = nalog.CreateDoc,
													 DateCreated = nalog.DateCreated,
													 DateUpdated = nalog.DateUpdated,
													 DateDoc = nalog.DateDoc,
													 Opis = nalog.Opis,
													 Receptura = nalog.Receptura,
													 RecepturaId = nalog.RecepturaId.GetValueOrDefault(),
													 Status = nalog.Status,
													 ObjekatProizvod = nalog.ObjekatProizvod,
													 ObjekatProizvodId = nalog.ObjekatProizvodId,
													 ObjekatMaterijal = nalog.ObjekatMaterijal,
													 ObjekatMaterijalId = nalog.ObjekatMaterijalId,
													 Partner = nalog.Partner,
													 PartnerId = nalog.PartnerId.GetValueOrDefault(),
													 VrstaVezniDokumentId = nalog.VrstaVezniDokumentId,
													 VezniDokumentId = nalog.VezniDokumentId,
													 ApplicationUser = nalog.ApplicationUser,
													 UserId = nalog.UserId,
													 ProizvodId = nalog.ProizvodId,
													 Kolicina = nalog.Kolicina,
													 JedMere = nalog.JedMere,
													 Cena = nalog.Cena,
													 Vrednost = nalog.Cena * nalog.Kolicina,
													 BrojVeznogDokumenta = nalog.BrojVeznogDokumenta
												 };
		IQueryable<ProizvodniNalogStavkeView> rstavke = from stavke in _context.ProizvodniNalogStavka.Where((ProizvodniNalogStavka d) => d.ProizvodniNalogId == id).Include((ProizvodniNalogStavka d) => d.Zalihe)
														select new ProizvodniNalogStavkeView
														{
															Id = stavke.Id,
															Stavka = stavke.Stavka,
															MaterijalId = stavke.MaterijalId,
															Naziv = stavke.Zalihe.Naziv,
															Zalihe = stavke.Zalihe,
															JedMere = stavke.JedMere,
															Cena = stavke.Cena,
															Kolicina = stavke.Kolicina,
															Skart = stavke.Skart,
															Vrednost = stavke.Kolicina * (1.0 - stavke.Skart / 100.0) * stavke.Cena
														};
		ProizvodniNalogStavkeViewModel proizvodniNalogStavkeViewModel = model;
		proizvodniNalogStavkeViewModel.ProizvodniNalogView = await source.FirstAsync();
		proizvodniNalogStavkeViewModel = model;
		proizvodniNalogStavkeViewModel.ProizvodniNalogStavkeView = await rstavke.ToListAsync();
		for (int i = model.ProizvodniNalogStavkeView.Count; i < 10; i++)
		{
			model.ProizvodniNalogStavkeView.Add(new ProizvodniNalogStavkeView());
		}
		if (model == null)
		{
			return NotFound();
		}
		List<SelectListItem> list = new SelectList(from d in _context.Partner
												   where (int)d.Tip != 3
												   orderby d.Naziv
												   select d, "Id", "Naziv").ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi poslovnog partnera",
			Value = "0",
			Selected = true
		});
		base.ViewData["PartnerId"] = list;
		base.ViewData["ObjekatMaterijalId"] = new SelectList(_context.Objekat.OrderBy((Objekat d) => d.Naziv), "Id", "Naziv", model.ProizvodniNalogView.ObjekatMaterijalId);
		base.ViewData["ObjekatProizvodId"] = new SelectList(_context.Objekat.OrderBy((Objekat d) => d.Naziv), "Id", "Naziv", model.ProizvodniNalogView.ObjekatProizvodId);
		list = new SelectList(from d in _context.VrstaDokumenta
							  where d.Skracenica == "N" || d.Skracenica == "NO"
							  orderby d.Naziv
							  select d, "Id", "Naziv").ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi vrstu dokumenta",
			Value = "0",
			Selected = true
		});
		base.ViewData["VrstaDokumentaId"] = list;
		list = new SelectList(from d in _context.Dokument
							  join v in _context.VrstaDokumenta on d.VrstaDokumentaId equals v.Id
							  where v.Skracenica == "N" || v.Skracenica == "NO"
							  orderby string.Concat(v.Naziv + " ", d.Id)
							  select new
							  {
								  Id = d.Id,
								  Naziv = string.Concat(string.Concat(string.Concat((v.Naziv ?? string.Empty) + " ", d.Broj ?? string.Empty), " "), d.DateDoc.ToString("dd/MM/yyyy"))
							  }, "Id", "Naziv").ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi dokument",
			Value = null,
			Selected = true
		});
		base.ViewData["VezniDokumentId"] = list;
		base.ViewData["UserId"] = _context.ApplicationUser.SingleOrDefault((ApplicationUser z) => z.Id == _userManager.GetUserId(User));
		list = new SelectList(from d in _context.Zalihe.ToList()
							  join vz in _context.VrstaZaliha on d.VrstaZalihaId equals vz.Id
							  orderby (vz.Naziv ?? string.Empty) + " " + d.Naziv + " " + (d.Marka ?? string.Empty)
							  select new
							  {
								  Id = d.Id,
								  Naziv = (vz.Naziv ?? string.Empty) + " " + d.Naziv + " " + (d.Marka ?? string.Empty)
							  }, "Id", "Naziv").ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi stavku",
			Value = "0",
			Selected = true
		});
		base.ViewData["ProizvodId"] = list;
		base.ViewData["MaterijalId"] = list;
		list = new SelectList(from d in _context.Receptura.ToList()
							  join z in _context.Zalihe on d.ProizvodId equals z.Id
							  orderby (z.VrstaZaliha.Naziv ?? string.Empty) + " " + z.Naziv + " " + (z.Marka ?? string.Empty)
							  select new
							  {
								  Id = d.Id,
								  Naziv = (z.VrstaZaliha.Naziv ?? string.Empty) + " " + z.Naziv + " " + (z.Marka ?? string.Empty)
							  }, "Id", "Naziv").ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi recepturu",
			Value = "0",
			Selected = true
		});
		base.ViewData["RecepturaId"] = list;
		base.ViewData["DateDoc"] = DateTime.Today.ToString("dd.MM.yyyy");
		return View(model);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(int id, ProizvodniNalogStavkeViewModel model)
	{
		if (id == 0)
		{
			return NotFound();
		}
		if (model.ProizvodniNalogView.ObjekatProizvodId == 0)
		{
			return CustomErrorMessage("Izaberite objekat skladištenja proizvoda", "Edit");
		}
		if (model.ProizvodniNalogView.ObjekatMaterijalId == 0)
		{
			return CustomErrorMessage("Izaberite objekat skladištenja materijala", "Edit");
		}
		if (model.ProizvodniNalogView.ProizvodId == 0)
		{
			return CustomErrorMessage("Izaberite proizvod", "Edit");
		}
		if (model.ProizvodniNalogView.RecepturaId == 0)
		{
			model.ProizvodniNalogView.RecepturaId = null;
		}
		if (model.ProizvodniNalogView.PartnerId == 0)
		{
			model.ProizvodniNalogView.PartnerId = null;
		}
		if (model.ProizvodniNalogStavkeView.Count == 0)
		{
			return CustomErrorMessage("Ne možete kreirati dokument bez stavki", "Edit");
		}
		try
		{
			ProizvodniNalog proizvodniNalog = _context.ProizvodniNalog.FirstOrDefault((ProizvodniNalog d) => d.Id == id);
			proizvodniNalog.DateUpdated = model.ProizvodniNalogView.DateUpdated;
			proizvodniNalog.DateDoc = model.ProizvodniNalogView.DateDoc;
			proizvodniNalog.Status = model.ProizvodniNalogView.Status;
			proizvodniNalog.PartnerId = model.ProizvodniNalogView.PartnerId;
			proizvodniNalog.ProizvodId = model.ProizvodniNalogView.ProizvodId;
			proizvodniNalog.ObjekatMaterijalId = model.ProizvodniNalogView.ObjekatMaterijalId;
			proizvodniNalog.ObjekatProizvodId = model.ProizvodniNalogView.ObjekatProizvodId;
			proizvodniNalog.Kolicina = model.ProizvodniNalogView.Kolicina;
			proizvodniNalog.JedMere = model.ProizvodniNalogView.JedMere;
			proizvodniNalog.Cena = model.ProizvodniNalogView.Cena;
			proizvodniNalog.RecepturaId = model.ProizvodniNalogView.RecepturaId;
			proizvodniNalog.UserId = model.ProizvodniNalogView.UserId;
			proizvodniNalog.VrstaVezniDokumentId = model.ProizvodniNalogView.VrstaVezniDokumentId;
			proizvodniNalog.VezniDokumentId = model.ProizvodniNalogView.VezniDokumentId;
			IList<ProizvodniNalogStavka> list = _context.ProizvodniNalogStavka.Where((ProizvodniNalogStavka d) => d.ProizvodniNalogId == (int?)id).ToList();
			if (model.ProizvodniNalogStavkeView.Any())
			{
				if (list.Count() > 0)
				{
					for (int i = 0; i < list.Count(); i++)
					{
						list[i].ProizvodniNalogId = id;
						list[i].Stavka = i + 1;
						list[i].MaterijalId = model.ProizvodniNalogStavkeView[i].MaterijalId;
						list[i].Kolicina = model.ProizvodniNalogStavkeView[i].Kolicina;
						list[i].JedMere = model.ProizvodniNalogStavkeView[i].JedMere;
						list[i].Skart = model.ProizvodniNalogStavkeView[i].Skart;
						list[i].Cena = model.ProizvodniNalogStavkeView[i].Cena;
					}
				}
				for (int i = list.Count(); i < model.ProizvodniNalogStavkeView.Count(); i++)
				{
					if (model.ProizvodniNalogStavkeView[i].MaterijalId > 0)
					{
						_context.ProizvodniNalogStavka.Add(new ProizvodniNalogStavka
						{
							ProizvodniNalogId = id,
							Stavka = i + 1,
							MaterijalId = model.ProizvodniNalogStavkeView[i].MaterijalId,
							Kolicina = model.ProizvodniNalogStavkeView[i].Kolicina,
							JedMere = model.ProizvodniNalogStavkeView[i].JedMere,
							Cena = model.ProizvodniNalogStavkeView[i].Cena,
							Skart = model.ProizvodniNalogStavkeView[i].Skart
						});
					}
				}
				await _context.SaveChangesAsync();
				return RedirectToAction("Edit", new { id });
			}
		}
		catch (DbUpdateConcurrencyException)
		{
			if (!ProizvodniNalogStavkeViewModelExists(model.ProizvodniNalogView.Id))
			{
				return NotFound();
			}
			throw;
		}
		base.ViewData["PartnerId"] = new SelectList(from d in _context.Partner
													where (int)d.Tip != 3
													orderby d.Naziv
													select d, "Id", "Naziv", model.ProizvodniNalogView.PartnerId);
		base.ViewData["ObjekatMaterijalId"] = new SelectList(_context.Objekat.OrderBy((Objekat d) => d.Naziv), "Id", "Naziv", model.ProizvodniNalogView.ObjekatMaterijalId);
		base.ViewData["ObjekatProizvodId"] = new SelectList(_context.Objekat.OrderBy((Objekat d) => d.Naziv), "Id", "Naziv", model.ProizvodniNalogView.ObjekatProizvodId);
		base.ViewData["VrstaDokumentaId"] = new SelectList(from d in _context.VrstaDokumenta
														   where d.Skracenica == "N" || d.Skracenica == "NO"
														   orderby d.Naziv
														   select d, "Id", "Naziv", model.ProizvodniNalogView.VrstaVezniDokumentId);
		base.ViewData["VezniDokumentId"] = new SelectList(from d in _context.Dokument.ToList()
														  join p in _context.Partner on d.PartnerId equals p.Id
														  join v in _context.VrstaDokumenta on d.VrstaDokumentaId equals v.Id
														  where v.Skracenica == "N" || v.Skracenica == "NO"
														  orderby v.Naziv + " " + d.Id
														  select new
														  {
															  Id = d.Id,
															  Naziv = v.Naziv + " " + d.Broj + d.DateDoc.ToString("dd/MM/yyyy")
														  }, "Id", "Naziv").ToList();
		base.ViewData["ProizvodId"] = new SelectList(_context.Zalihe, "Id", "Naziv", model.ProizvodniNalogView.ProizvodId);
		base.ViewData["UserId"] = _context.ApplicationUser.SingleOrDefault((ApplicationUser z) => z.Id == _userManager.GetUserId(User));
		base.ViewData["MaterijalId"] = new SelectList(from d in _context.Zalihe.ToList()
													  join vz in _context.VrstaZaliha on d.VrstaZalihaId equals vz.Id
													  orderby (vz.Naziv ?? string.Empty) + " " + d.Naziv + " " + (d.Marka ?? string.Empty)
													  select new
													  {
														  Id = d.Id,
														  Naziv = (vz.Naziv ?? string.Empty) + " " + d.Naziv + " " + (d.Marka ?? string.Empty)
													  }, "Id", "Naziv");
		base.ViewData["RecepturaId"] = new SelectList(from d in _context.Receptura.ToList()
													  join z in _context.Zalihe on d.ProizvodId equals z.Id
													  join vz in _context.VrstaZaliha on z.VrstaZalihaId equals vz.Id
													  orderby (vz.Naziv ?? string.Empty) + " " + z.Naziv + " " + (z.Marka ?? string.Empty)
													  select new
													  {
														  Id = d.Id,
														  Naziv = (vz.Naziv ?? string.Empty) + " " + z.Naziv + " " + (z.Marka ?? string.Empty)
													  }, "Id", "Naziv");
		return View(model);
	}

	public async Task<IActionResult> Delete(int? id)
	{
		if (!id.HasValue)
		{
			return NotFound();
		}
		ProizvodniNalog proizvodniNalog = await _context.ProizvodniNalog.Include((ProizvodniNalog p) => p.ApplicationUser).Include((ProizvodniNalog p) => p.ObjekatMaterijal).Include((ProizvodniNalog p) => p.Partner)
			.Include((ProizvodniNalog p) => p.VrstaDokumenta)
			.Include((ProizvodniNalog p) => p.Zalihe)
			.FirstOrDefaultAsync((ProizvodniNalog m) => (int?)m.Id == id);
		if (proizvodniNalog == null)
		{
			return NotFound();
		}
		return View(proizvodniNalog);
	}

	[HttpPost]
	[ActionName("Delete")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> DeleteConfirmed(int id)
	{
		ProizvodniNalog proizvodniNalog = await _context.ProizvodniNalog.FindAsync(id);
		_context.ProizvodniNalog.Remove(proizvodniNalog);
		if (proizvodniNalog.Status == StatusDokumenta.Zatvoren)
		{
			return CustomErrorMessage("Ne možete obrisati dokument koji je zatvoren ", "Index");
		}
		List<ProizvodniNalogStavka> list = await _context.ProizvodniNalogStavka.Where((ProizvodniNalogStavka d) => d.ProizvodniNalogId == (int?)id).ToListAsync();
		if (list != null)
		{
			_context.ProizvodniNalogStavka.RemoveRange(list);
		}
		await _context.SaveChangesAsync();
		return RedirectToAction("Index");
	}

	[ValidateAntiForgeryToken]
	public async Task<IActionResult> DeleteItems(int id)
	{
		List<ProizvodniNalogStavka> list = await _context.ProizvodniNalogStavka.Where((ProizvodniNalogStavka d) => d.ProizvodniNalogId == (int?)id).ToListAsync();
		if (list != null)
		{
			_context.ProizvodniNalogStavka.RemoveRange(list);
		}
		(await _context.ProizvodniNalog.Where((ProizvodniNalog d) => d.Id == id).SingleAsync()).RecepturaId = null;
		await _context.SaveChangesAsync();
		return RedirectToAction("Edit", new { id });
	}

	[HttpPost]
	[ActionName("DeleteItem")]
	public async Task<IActionResult> DeleteItem(int id, int stavka)
	{
		ProizvodniNalogStavka proizvodniNalogStavka = await _context.ProizvodniNalogStavka.Where((ProizvodniNalogStavka d) => d.Stavka == (int?)stavka && d.ProizvodniNalogId == (int?)id).FirstAsync();
		if (proizvodniNalogStavka != null)
		{
			_context.ProizvodniNalogStavka.Remove(proizvodniNalogStavka);
		}
		await _context.SaveChangesAsync();
		List<ProizvodniNalogStavka> list = await _context.ProizvodniNalogStavka.Where((ProizvodniNalogStavka d) => d.ProizvodniNalogId == (int?)id).ToListAsync();
		if (list.Any())
		{
			int num = 0;
			foreach (ProizvodniNalogStavka item in list)
			{
				item.Stavka = num + 1;
				num++;
			}
			_context.ProizvodniNalogStavka.UpdateRange(list);
		}
		await _context.SaveChangesAsync();
		return RedirectToAction("Edit", new { id });
	}

	public async Task<IActionResult> Final(int idpn, string idchk)
	{
		bool chk = Convert.ToBoolean(idchk);
		VrstaDokumenta vrstavezni = _context.VrstaDokumenta.Where((VrstaDokumenta d) => d.Naziv.Contains("Proizvodni Nalog")).FirstOrDefault();
		ProizvodniNalog proizvodniNalog = await _context.ProizvodniNalog.FindAsync(idpn);
		proizvodniNalog.DateUpdated = DateTime.Today;
		proizvodniNalog.UserId = _userManager.GetUserId(base.User);
		proizvodniNalog.CreateDoc = chk;
		if (chk)
		{
			using (new ApplicationDbContext())
			{
				Dokument intotp3 = new Dokument
				{
					DateCreated = DateTime.Today,
					DateUpdated = DateTime.Today,
					DateDoc = DateTime.Today,
					UserId = _userManager.GetUserId(base.User),
					VrstaDokumentaId = VrstaDokumenta("IM"),
					Status = StatusDokumenta.Otvoren,
					ObjekatId = proizvodniNalog.ObjekatMaterijalId,
					VezniDokumentId = idpn,
					VrstaVezniDokumentId = vrstavezni.Id
				};
				_context.Dokument.Add(intotp3);
				await _context.SaveChangesAsync();
				IQueryable<ProizvodniNalogStavka> queryable = _context.ProizvodniNalogStavka.Where((ProizvodniNalogStavka d) => d.ProizvodniNalogId == (int?)idpn);
				int num = 0;
				foreach (ProizvodniNalogStavka item in queryable)
				{
					num++;
					_context.DokumentStavka.Add(new DokumentStavka
					{
						DokumentId = intotp3.Id,
						Stavka = num,
						ZaliheId = item.MaterijalId,
						Kolicina = item.Kolicina,
						Cena = item.Cena,
						JedMere = item.JedMere
					});
				}
			}
			using (new ApplicationDbContext())
			{
				Dokument intotp3 = new Dokument
				{
					DateCreated = DateTime.Today,
					DateUpdated = DateTime.Today,
					DateDoc = DateTime.Today,
					UserId = _userManager.GetUserId(base.User),
					VrstaDokumentaId = VrstaDokumenta("PP"),
					Status = StatusDokumenta.Otvoren,
					ObjekatId = proizvodniNalog.ObjekatProizvodId,
					VezniDokumentId = idpn,
					VrstaVezniDokumentId = vrstavezni.Id
				};
				_context.Dokument.Add(intotp3);
				await _context.SaveChangesAsync();
				int num = 1;
				_context.DokumentStavka.Add(new DokumentStavka
				{
					DokumentId = intotp3.Id,
					Stavka = num,
					ZaliheId = proizvodniNalog.ProizvodId,
					Kolicina = proizvodniNalog.Kolicina,
					Cena = proizvodniNalog.Cena,
					JedMere = proizvodniNalog.JedMere
				});
			}
			using (new ApplicationDbContext())
			{
				Dokument intotp3 = new Dokument
				{
					DateCreated = DateTime.Today,
					DateUpdated = DateTime.Today,
					DateDoc = DateTime.Today,
					UserId = _userManager.GetUserId(base.User),
					VrstaDokumentaId = VrstaDokumenta("O"),
					Status = StatusDokumenta.Otvoren,
					ObjekatId = proizvodniNalog.ObjekatProizvodId,
					PartnerId = proizvodniNalog.PartnerId,
					VezniDokumentId = idpn,
					VrstaVezniDokumentId = vrstavezni.Id
				};
				_context.Dokument.Add(intotp3);
				await _context.SaveChangesAsync();
				int num = 1;
				_context.DokumentStavka.Add(new DokumentStavka
				{
					DokumentId = intotp3.Id,
					Stavka = num,
					ZaliheId = proizvodniNalog.ProizvodId,
					Kolicina = proizvodniNalog.Kolicina,
					Cena = proizvodniNalog.Cena,
					JedMere = proizvodniNalog.JedMere
				});
			}
		}
		proizvodniNalog.Status = StatusDokumenta.Zatvoren;
		await _context.SaveChangesAsync();
		return RedirectToAction("Edit", new
		{
			id = idpn
		});
	}

	private bool ProizvodniNalogExists(int id)
	{
		return _context.ProizvodniNalog.Any((ProizvodniNalog e) => e.Id == id);
	}

	public string GetUser()
	{
		IQueryable<string> source = from table in _context.ApplicationUser
									where table.Id == _userManager.GetUserId(User)
									select string.Concat(table.FirstName + " ", table.LastName);
		return source.SingleOrDefault();
	}

	public double GetProsecnaCena(int? proizvodid, int objekatid)
	{
		double? num = (from table in _context.ObjekatZalihe
					   where (int?)table.ZaliheId == proizvodid && table.ObjekatId == (int?)objekatid
					   select table.Cena).SingleOrDefault();
		if (num.HasValue)
		{
			return num.Value;
		}
		return 0.0;
	}


	public IActionResult CustomErrorMessage(string e, string url, string c = "ProizvodniNalog")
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

	private bool ProizvodniNalogStavkeViewModelExists(int id)
	{
		return _context.ProizvodniNalog.Any((ProizvodniNalog e) => e.Id == id);
	}

	[AcceptVerbs(new string[] { })]
	public async Task<IActionResult> SetCreateDoc(int idpn, bool idchk)
	{
		ProizvodniNalog model = await _context.ProizvodniNalog.FindAsync(idpn);
		model.CreateDoc = idchk;
		_context.ProizvodniNalog.Update(model);
		await _context.SaveChangesAsync();
		return Json(model);
	}

	public IActionResult SetNalogItems(int? idNalog)
	{
		if (!idNalog.HasValue)
		{
			return NotFound();
		}
		List<ProizvodniNalogStavkeView> data = new List<ProizvodniNalogStavkeView>();
		IQueryable<ProizvodniNalogStavka> queryable = _context.ProizvodniNalogStavka.Where((ProizvodniNalogStavka d) => d.ProizvodniNalogId == idNalog);
		if (!queryable.Any())
		{
			return CustomErrorMessage("Stavke ne postoje!", "Create");
		}
		_context.ProizvodniNalogStavka.RemoveRange(queryable);
		_context.SaveChanges();
		return Json(data);
	}

	[AcceptVerbs(new string[] { })]
	public IActionResult GetItemsNalogCena(int idZalihe, int? idObjekat)
	{
		ProizvodniNalogStavkeView proizvodniNalogStavkeView = new ProizvodniNalogStavkeView();
		Zalihe zalihe = _context.Zalihe.Where((Zalihe z) => z.Id == idZalihe).FirstOrDefault();
		ObjekatZalihe objekatZalihe = _context.ObjekatZalihe.Where((ObjekatZalihe z) => z.ObjekatId == idObjekat && z.ZaliheId == idZalihe).FirstOrDefault();
		if (objekatZalihe == null)
		{
			proizvodniNalogStavkeView.Cena = 0.0;
		}
		else
		{
			proizvodniNalogStavkeView.Cena = ((objekatZalihe.Cena.ToString() != string.Empty) ? objekatZalihe.Cena : 0.0);
		}
		proizvodniNalogStavkeView.Vrednost = proizvodniNalogStavkeView.Kolicina * proizvodniNalogStavkeView.Cena;
		return Json(proizvodniNalogStavkeView);
	}

	[AcceptVerbs(new string[] { })]
	public IActionResult GetItemsReceptura(int? idReceptura, int idObjekatMaterijal, double kolicinaProizvoda)
	{
		if (!idReceptura.HasValue)
		{
			return CustomErrorMessage("Greška u dodavanju recepture", "Create");
		}
		List<ProizvodniNalogStavkeView> list = new List<ProizvodniNalogStavkeView>();
		if (list.Count() > 0)
		{
			return CustomErrorMessage("Ne možete dodatu ponovo stavke", "Create");
		}
		IQueryable<RecepturaStavka> queryable = _context.RecepturaStavka.Where((RecepturaStavka d) => (int?)d.RecepturaId == idReceptura);
		double num = 0.0;
		int num2 = 0;
		foreach (RecepturaStavka item in queryable)
		{
			num = GetProsecnaCena(item.MaterijalId, idObjekatMaterijal);
			list.Add(new ProizvodniNalogStavkeView());
			list[num2].Stavka = item.Stavka;
			list[num2].MaterijalId = item.MaterijalId;
			list[num2].Kolicina = item.Kolicina * kolicinaProizvoda;
			list[num2].JedMere = item.JedMere;
			list[num2].Cena = num;
			list[num2].Skart = item.Skart;
			list[num2].Vrednost = item.Kolicina * (1.0 - item.Skart / 100.0) * num;
			num2++;
		}
		return Json(list);
	}

	[AcceptVerbs(new string[] { })]
	public IActionResult GetItemNalog(int? idMaterijal, int idObjekatMaterijal)
	{
		if (!idMaterijal.HasValue)
		{
			return NotFound();
		}
		ProizvodniNalogStavkeView proizvodniNalogStavkeView = new ProizvodniNalogStavkeView();
		Zalihe zalihe = _context.Zalihe.SingleOrDefault((Zalihe d) => (int?)d.Id == idMaterijal);
		double num2 = 0.0;
		num2 = GetProsecnaCena(idMaterijal, idObjekatMaterijal);
		proizvodniNalogStavkeView.JedMere = zalihe.JedMere;
		proizvodniNalogStavkeView.Vrednost = proizvodniNalogStavkeView.Kolicina * (1.0 - proizvodniNalogStavkeView.Skart / 100.0) *  num2;
		return Json(proizvodniNalogStavkeView);
	}

	[AcceptVerbs(new string[] { })]
	public IActionResult GetNalogProizvod(int? idProizvod)
	{
		ProizvodniNalog proizvodniNalog = new ProizvodniNalog();
		if (idProizvod.HasValue)
		{
			Zalihe zalihe = _context.Zalihe.Where((Zalihe d) => (int?)d.Id == idProizvod).SingleOrDefault();
			proizvodniNalog.JedMere = zalihe.JedMere;
		}
		return Json(proizvodniNalog);
	}

	[AcceptVerbs(new string[] { })]
	public IActionResult GetItemsValues(double kolicina, double skart, double cena)
	{
		ProizvodniNalogStavkeView data = new ProizvodniNalogStavkeView
		{
			Vrednost = kolicina * (1.0 - skart / 100.0) * cena
		};
		return Json(data);
	}

	[AcceptVerbs(new string[] { })]
	public IActionResult GetUkupniTrosak(double kolicina, double cena)
	{
		ProizvodniNalogStavkeView data = new ProizvodniNalogStavkeView
		{
			Vrednost = kolicina * cena
		};
		return Json(data);
	}

	public int VrstaDokumenta(string skr)
	{
		return _context.VrstaDokumenta.FirstOrDefault((VrstaDokumenta d) => d.Skracenica == skr).Id;
	}

	public IActionResult DownloadExcelDocument(int? id)
	{
		string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
		string fileDownloadName = "proizvodnalog" + id + ".xlsx";
		IQueryable<ProizvodniNalogView> queryable = from p in _context.ProizvodniNalog
													where (int?)p.Id == id
													select new ProizvodniNalogView
													{
														Id = p.Id,
														DateDoc = p.DateDoc,
														Zalihe = p.Zalihe,
														ObjekatMaterijal = p.ObjekatMaterijal,
														ObjekatProizvod = p.ObjekatProizvod,
														PartnerId = p.PartnerId,
														Partner = p.Partner,
														ProizvodId = p.ProizvodId,
														Kolicina = p.Kolicina,
														Cena = p.Cena,
														JedMere = p.JedMere,
														Vrednost = p.Kolicina * p.Cena
													};
		if (queryable == null)
		{
			return RedirectToAction("Index");
		}
		IQueryable<ProizvodniNalogStavkeView> queryable2 = from stavke in _context.ProizvodniNalogStavka
														   where stavke.ProizvodniNalogId == id
														   select new ProizvodniNalogStavkeView
														   {
															   ProizvodniNalogId = stavke.ProizvodniNalogId,
															   Id = stavke.Id,
															   Stavka = stavke.Stavka,
															   MaterijalId = stavke.MaterijalId,
															   Naziv = string.Concat(string.Concat(string.Concat((_context.VrstaZaliha.FirstOrDefault((VrstaZaliha d) => d.Id == stavke.MaterijalId).Naziv ?? string.Empty) + " ", stavke.Zalihe.Naziv), " "), stavke.Zalihe.Marka ?? string.Empty),
															   Kolicina = stavke.Kolicina,
															   JedMere = stavke.JedMere
														   };
		if (queryable2 == null)
		{
			return RedirectToAction("Index");
		}
		try
		{
			using XLWorkbook xLWorkbook = new XLWorkbook();
			IXLWorksheet iXLWorksheet = xLWorkbook.Worksheets.Add("Proizvod");
			iXLWorksheet.Cell(1, 1).Value = "Naručilac";
			iXLWorksheet.Cell(1, 2).Value = "Proizvod";
			iXLWorksheet.Cell(1, 3).Value = "Količina";
			iXLWorksheet.Cell(1, 4).Value = "JedMere";
			for (int i = 1; i <= queryable.Count(); i++)
			{
				iXLWorksheet.Cell(i + 1, 1).Value = queryable.SingleOrDefault().Partner.Naziv;
				iXLWorksheet.Cell(i + 1, 2).Value = queryable.SingleOrDefault().Zalihe.Naziv + " " + (queryable.SingleOrDefault().Zalihe.Marka ?? string.Empty);
				iXLWorksheet.Cell(i + 1, 3).Value = queryable.SingleOrDefault().Kolicina;
				iXLWorksheet.Cell(i + 1, 4).Value = queryable.SingleOrDefault().JedMere;
			}
			List<ProizvodniNalogStavkeView> list = queryable2.ToList();
			iXLWorksheet.Cell(4, 1).Value = "Stavka";
			iXLWorksheet.Cell(4, 2).Value = "Materijal";
			iXLWorksheet.Cell(4, 3).Value = "Količina";
			iXLWorksheet.Cell(4, 4).Value = "JedMere";
			int num = 0;
			for (int j = 4; j < queryable2.Count() + 4; j++)
			{
				iXLWorksheet.Cell(j + 1, 1).Value = list[num].Stavka;
				iXLWorksheet.Cell(j + 1, 2).Value = list[num].Naziv;
				iXLWorksheet.Cell(j + 1, 3).Value = list[num].Kolicina;
				iXLWorksheet.Cell(j + 1, 4).Value = list[num].JedMere;
				num++;
			}
			using MemoryStream memoryStream = new MemoryStream();
			xLWorkbook.SaveAs(memoryStream);
			byte[] fileContents = memoryStream.ToArray();
			return File(fileContents, contentType, fileDownloadName);
		}
		catch
		{
			return RedirectToAction("Index");
		}
	}
}
