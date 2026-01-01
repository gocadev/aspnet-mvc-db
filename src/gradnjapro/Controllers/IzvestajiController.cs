// gradnjapro.Controllers.Izvestaji
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using gradnjapro.Models;
using gradnjapro.Models.ReportViewModels.OtpremaKupcima;
using gradnjapro.Models.ReportViewModels.OtpremaMaterijali;
using gradnjapro.Models.ReportViewModels.PrimljeniMaterijali;
using gradnjapro.Models.ReportViewModels.PrimljenjiMaterijali;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "UserAdmin, Korisnik, SuperAdmin")]
public class Izvestaji : Controller
{
	public static volatile List<MaterijaliParametri> resprijem1;

	public static volatile List<MaterijalKolicina> resprijem2;

	public static volatile List<OtpremaMaterijali> resotprema1;

	public static volatile List<OtpremaMaterijaliZbirno> resotprema2;

	public static volatile List<PotraznjaKolicina> resotpremakupci1;

	public static volatile List<OtpremaKolicinaSkladista> resotpremakupci2;

	public static volatile List<OtpremaZaliheKolicina> resotpremakupci3;

	private readonly ApplicationDbContext _context;

	private readonly UserManager<ApplicationUser> _userManager;

	private readonly IWebHostEnvironment _env;

	public string prijemNaziv;

	public Izvestaji(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
	{
		_context = context;
		_userManager = userManager;
		_env = env;
	}

	public IActionResult Prijem()
	{
		PrimljeniMaterijaliObjekat primljeniMaterijaliObjekat = new PrimljeniMaterijaliObjekat();
		List<SelectListItem> list = new SelectList(_context.Objekat, "Id", "Naziv", primljeniMaterijaliObjekat.ObjekatId).OrderBy((SelectListItem d) => d.Text).ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi objekat",
			Value = "0",
			Selected = true
		});
		base.ViewData["ObjekatId"] = list;
		primljeniMaterijaliObjekat.OdDatuma = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
		primljeniMaterijaliObjekat.DoDatuma = DateTime.Today;
		return View(primljeniMaterijaliObjekat);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public IActionResult Prijem(PrimljeniMaterijaliObjekat model)
	{
		return RedirectToAction("PrijemIzvestaj", new { model.ObjekatId, model.OdDatuma, model.DoDatuma });
	}

	public async Task<IActionResult> PrijemIzvestaj(int objekatId, DateTime odDatuma, DateTime doDatuma)
	{
		int idObjekat = objekatId;
		if (objekatId == 0)
		{
			return CustomErrorMessage("Izaberite objekat", "Prijem");
		}
		base.ViewData["ObjekatId"] = _context.Objekat.FirstOrDefault((Objekat d) => d.Id == objekatId).Naziv;
		base.ViewData["OdDatuma"] = odDatuma;
		base.ViewData["DoDatuma"] = doDatuma;
		prijemNaziv = "Prijem materijala proizvoda u " + _context.Objekat.FirstOrDefault((Objekat d) => d.Id == objekatId).Naziv + " od datuma " + odDatuma.ToString() + " do datuma " + doDatuma;
		List<MaterijaliParametri> results = await (from d in _context.DokumentStavka
			where (d.Dokument.ObjekatId == (int?)idObjekat || idObjekat == 0) && d.Dokument.VrstaDokumenta.Skracenica == "P" && d.Dokument.DateDoc >= odDatuma && d.Dokument.DateDoc <= doDatuma && (int)d.Dokument.Status == 1
			orderby d.Dokument.DateDoc, d.Dokument.PartnerId, d.Dokument.PrevoznikId
			group d by new
			{
				d.Dokument.DateDoc,
				d.Dokument.VrstaDokumentaId,
				d.Dokument.PartnerId,
				d.Dokument.PrevoznikId,
				d.ZaliheId
			} into d
			select new MaterijaliParametri
			{
				DateDoc = d.Key.DateDoc,
				VrstaDokumentaId = d.Key.VrstaDokumentaId,
				PartnerId = d.Key.PartnerId,
				PrevoznikId = d.Key.PrevoznikId,
				MaterijalId = d.Key.ZaliheId,
				Kolicina = d.Sum((DokumentStavka d) => d.Kolicina)
			}).Union(from d in _context.DokumentStavka
			where (d.Dokument.ObjekatId == (int?)idObjekat || idObjekat == 0) && d.Dokument.VrstaDokumenta.Skracenica == "PP" && d.Dokument.DateDoc >= odDatuma && d.Dokument.DateDoc <= doDatuma && (int)d.Dokument.Status == 1
			orderby d.Dokument.DateDoc, d.Dokument.ObjekatId, d.Dokument.PrevoznikId
			group d by new
			{
				d.Dokument.DateDoc,
				d.Dokument.VrstaDokumentaId,
				d.Dokument.ObjekatId,
				d.Dokument.PrevoznikId,
				d.ZaliheId
			} into d
			select new MaterijaliParametri
			{
				DateDoc = d.Key.DateDoc,
				VrstaDokumentaId = d.Key.VrstaDokumentaId,
				PartnerId = d.Key.ObjekatId,
				PrevoznikId = d.Key.PrevoznikId,
				MaterijalId = d.Key.ZaliheId,
				Kolicina = d.Sum((DokumentStavka d) => d.Kolicina)
			}).ToListAsync();
		if (!results.Any())
		{
			return CustomErrorMessage("Nema podataka za prikaz", "Prijem");
		}
		foreach (MaterijaliParametri group2 in results)
		{
			if (group2.VrstaDokumentaId == _context.VrstaDokumenta.First((VrstaDokumenta d) => d.Skracenica == "P").Id)
			{
				group2.PartnerNaziv = ((group2.PartnerId != 0 && group2.PartnerId.HasValue) ? _context.Partner.FirstOrDefault((Partner d) => (int?)d.Id == group2.PartnerId).Naziv : "/");
			}
			else
			{
				group2.PartnerNaziv = ((group2.PartnerId != 0 && group2.PartnerId.HasValue) ? _context.Objekat.FirstOrDefault((Objekat d) => (int?)d.Id == group2.PartnerId).Naziv : "/");
			}
			group2.PrevoznikNaziv = ((group2.PrevoznikId != 0 && group2.PrevoznikId.HasValue) ? _context.Partner.FirstOrDefault((Partner d) => (int?)d.Id == group2.PrevoznikId).Naziv : "/");
			group2.MaterijalNaziv = _context.VrstaZaliha.FirstOrDefault((VrstaZaliha d) => (int?)d.Id == _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group2.MaterijalId).VrstaZalihaId).Naziv + " " + _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group2.MaterijalId).Naziv + " " + (_context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group2.MaterijalId).Marka ?? " ");
			group2.JedMere = _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group2.MaterijalId).JedMere ?? " ";
		}
		PrimljeniMaterijali model = new PrimljeniMaterijali
		{
			MaterijaliParametri = results
		};
		resprijem1 = results.ToList();
		List<MaterijalKolicina> list = await (from d in _context.DokumentStavka
			where (d.Dokument.ObjekatId == (int?)idObjekat || idObjekat == 0) && d.Dokument.VrstaDokumenta.Skracenica == "P" && d.Dokument.DateDoc >= odDatuma && d.Dokument.DateDoc <= doDatuma && (int)d.Dokument.Status == 1
			orderby d.Dokument.DateDoc, d.Dokument.PartnerId, d.Dokument.PrevoznikId
			group d by new { d.ZaliheId } into d
			select new MaterijalKolicina
			{
				MaterijalId = d.Key.ZaliheId,
				Kolicina = d.Sum((DokumentStavka d) => d.Kolicina)
			}).Union(from d in _context.DokumentStavka
			where (d.Dokument.ObjekatId == (int?)idObjekat || idObjekat == 0) && d.Dokument.VrstaDokumenta.Skracenica == "PP" && d.Dokument.DateDoc >= odDatuma && d.Dokument.DateDoc <= doDatuma && (int)d.Dokument.Status == 1
			orderby d.Dokument.DateDoc, d.Dokument.ObjekatId, d.Dokument.PrevoznikId
			group d by new { d.ZaliheId } into d
			select new MaterijalKolicina
			{
				MaterijalId = d.Key.ZaliheId,
				Kolicina = d.Sum((DokumentStavka d) => d.Kolicina)
			}).ToListAsync();
		if (!list.Any())
		{
			return CustomErrorMessage("Nema podataka za prikaz", "Prijem");
		}
		foreach (MaterijalKolicina group in list)
		{
			group.MaterijalNaziv = _context.VrstaZaliha.FirstOrDefault((VrstaZaliha d) => (int?)d.Id == _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group.MaterijalId).VrstaZalihaId).Naziv + " " + _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group.MaterijalId).Naziv + " " + (_context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group.MaterijalId).Marka ?? " ");
			group.JedMere = _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group.MaterijalId).JedMere ?? " ";
		}
		resprijem2 = list.ToList();
		model.MaterijaliParametri = results;
		model.MaterijaliKolicina = list;
		return View(model);
	}

	public IActionResult Otprema()
	{
		PrimljeniMaterijaliObjekat primljeniMaterijaliObjekat = new PrimljeniMaterijaliObjekat();
		List<SelectListItem> list = new SelectList(_context.Objekat, "Id", "Naziv", primljeniMaterijaliObjekat.ObjekatId).OrderBy((SelectListItem d) => d.Text).ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi objekat",
			Value = "0",
			Selected = true
		});
		base.ViewData["ObjekatId"] = list;
		primljeniMaterijaliObjekat.OdDatuma = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
		primljeniMaterijaliObjekat.DoDatuma = DateTime.Today;
		return View(primljeniMaterijaliObjekat);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public IActionResult Otprema(PrimljeniMaterijaliObjekat model)
	{
		return RedirectToAction("OtpremaIzvestaj", new { model.ObjekatId, model.OdDatuma, model.DoDatuma });
	}

	public async Task<IActionResult> OtpremaIzvestaj(int objekatId, DateTime odDatuma, DateTime doDatuma)
	{
		int idObjekat = objekatId;
		if (objekatId == 0)
		{
			return CustomErrorMessage("Izaberite objekat", "Otprema");
		}
		OtpremaMaterijaliView model = new OtpremaMaterijaliView();
		List<OtpremaMaterijali> list = await (from d in _context.DokumentStavka
			where (d.Dokument.ObjekatId == (int?)idObjekat || idObjekat == 0) && d.Dokument.VrstaDokumenta.Skracenica == "O" && d.Dokument.DateDoc >= odDatuma && d.Dokument.DateDoc <= doDatuma && (int)d.Dokument.Status == 1
			orderby d.Dokument.DateDoc, d.Dokument.PartnerId
			group d by new
			{
				d.Dokument.DateDoc,
				d.Dokument.VrstaDokumentaId,
				d.Dokument.PartnerId,
				d.ZaliheId
			} into d
			select new OtpremaMaterijali
			{
				DatumOtpreme = d.Key.DateDoc,
				VrstaDokumentaId = d.Key.VrstaDokumentaId,
				PartnerId = (int)d.Key.PartnerId,
				MaterijalId = d.Key.ZaliheId,
				Kolicina = d.Sum((DokumentStavka d) => d.Kolicina)
			}).Union(from d in _context.DokumentStavka
			where (d.Dokument.ObjekatId == (int?)idObjekat || idObjekat == 0) && d.Dokument.VrstaDokumenta.Skracenica == "IM" && d.Dokument.DateDoc >= odDatuma && d.Dokument.DateDoc <= doDatuma && (int)d.Dokument.Status == 1
			orderby d.Dokument.DateDoc, d.Dokument.ObjekatId
			group d by new
			{
				d.Dokument.DateDoc,
				d.Dokument.VrstaDokumentaId,
				d.Dokument.ObjekatId,
				d.ZaliheId
			} into d
			select new OtpremaMaterijali
			{
				DatumOtpreme = d.Key.DateDoc,
				VrstaDokumentaId = d.Key.VrstaDokumentaId,
				PartnerId = (int)d.Key.ObjekatId,
				MaterijalId = d.Key.ZaliheId,
				Kolicina = d.Sum((DokumentStavka d) => d.Kolicina)
			}).ToListAsync();
		if (!list.Any())
		{
			return CustomErrorMessage("Nema podataka za prikaz", "Otprema");
		}
		foreach (OtpremaMaterijali group2 in list)
		{
			group2.MaterijalNaziv = _context.VrstaZaliha.FirstOrDefault((VrstaZaliha d) => (int?)d.Id == _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group2.MaterijalId).VrstaZalihaId).Naziv + " " + _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group2.MaterijalId).Naziv + " " + (_context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group2.MaterijalId).Marka ?? " ");
			group2.JedMere = _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group2.MaterijalId).JedMere ?? " ";
			if (group2.VrstaDokumentaId == _context.VrstaDokumenta.First((VrstaDokumenta d) => d.Skracenica == "O").Id)
			{
				group2.PartnerNaziv = ((group2.PartnerId != 0 && group2.PartnerId.HasValue) ? _context.Partner.FirstOrDefault((Partner d) => (int?)d.Id == group2.PartnerId).Naziv : "/");
			}
			else
			{
				group2.PartnerNaziv = ((group2.PartnerId != 0 && group2.PartnerId.HasValue) ? _context.Objekat.FirstOrDefault((Objekat d) => (int?)d.Id == group2.PartnerId).Naziv : "/");
			}
		}
		model.OtpremaMaterijali = list.ToList();
		base.ViewData["ObjekatId"] = _context.Objekat.FirstOrDefault((Objekat d) => d.Id == idObjekat).Naziv;
		resotprema1 = list.ToList();
		List<OtpremaMaterijaliZbirno> list2 = await (from d in _context.DokumentStavka
			where (d.Dokument.ObjekatId == (int?)idObjekat || idObjekat == 0) && d.Dokument.VrstaDokumenta.Skracenica == "O" && d.Dokument.DateDoc >= odDatuma && d.Dokument.DateDoc <= doDatuma && (int)d.Dokument.Status == 1
			group d by new { d.ZaliheId } into d
			select new OtpremaMaterijaliZbirno
			{
				MaterijalId = d.Key.ZaliheId,
				Kolicina = d.Sum((DokumentStavka d) => d.Kolicina)
			}).Union(from d in _context.DokumentStavka
			where (d.Dokument.ObjekatId == (int?)idObjekat || idObjekat == 0) && d.Dokument.VrstaDokumenta.Skracenica == "IM" && d.Dokument.DateDoc >= odDatuma && d.Dokument.DateDoc <= doDatuma && (int)d.Dokument.Status == 1
			group d by new { d.ZaliheId } into d
			select new OtpremaMaterijaliZbirno
			{
				MaterijalId = d.Key.ZaliheId,
				Kolicina = d.Sum((DokumentStavka d) => d.Kolicina)
			}).ToListAsync();
		if (!list2.Any())
		{
			return CustomErrorMessage("Nema podataka za prikaz", "Otprema");
		}
		foreach (OtpremaMaterijaliZbirno group in list2)
		{
			group.MaterijalNaziv = _context.VrstaZaliha.FirstOrDefault((VrstaZaliha d) => (int?)d.Id == _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group.MaterijalId).VrstaZalihaId).Naziv + " " + _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group.MaterijalId).Naziv + " " + (_context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group.MaterijalId).Marka ?? " ");
			group.JedMere = _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group.MaterijalId).JedMere ?? " ";
		}
		model.OtpremaMaterijaliZbirno = list2.ToList();
		resotprema2 = list2.ToList();
		return View(model);
	}

	public IActionResult OtpremaKupci()
	{
		PrimljeniMaterijaliObjekat primljeniMaterijaliObjekat = new PrimljeniMaterijaliObjekat();
		List<SelectListItem> list = new SelectList(_context.Partner, "Id", "Naziv", primljeniMaterijaliObjekat.ObjekatId).OrderBy((SelectListItem d) => d.Text).ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi kupca",
			Value = "0",
			Selected = true
		});
		base.ViewData["PartnerId"] = list;
		primljeniMaterijaliObjekat.OdDatuma = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
		primljeniMaterijaliObjekat.DoDatuma = DateTime.Today;
		return View(primljeniMaterijaliObjekat);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public IActionResult OtpremaKupci(PrimljeniMaterijaliObjekat model)
	{
		return RedirectToAction("OtpremaKupciIzvestaj", new { model.ObjekatId, model.OdDatuma, model.DoDatuma });
	}

	public async Task<IActionResult> OtpremaKupciIzvestaj(int objekatId, DateTime odDatuma, DateTime doDatuma)
	{
		if (objekatId == 0)
		{
			return CustomErrorMessage("Izaberite kupca", "OtpremaKupci");
		}
		List<OtpremaView> results = await (from d in _context.Dokument
			where (d.PartnerId == (int?)objekatId || objekatId == 0) && (d.VrstaDokumenta.Skracenica == "O" || d.VrstaDokumenta.Skracenica == "IM") && d.DateDoc >= odDatuma && d.DateDoc <= doDatuma && (int)d.Status == 1
			orderby d.DateDoc, d.PartnerId, d.PrevoznikId
			group d by new { d.DateDoc, d.PartnerId } into d
			select new OtpremaView
			{
				DatumOtpreme = d.Key.DateDoc,
				PartnerId = d.Key.PartnerId.GetValueOrDefault()
			}).ToListAsync();
		if (!results.Any())
		{
			return CustomErrorMessage("Nema podataka za prikaz", "OtpremaKupci");
		}
		foreach (OtpremaView group5 in results)
		{
			group5.PartnerNaziv = ((group5.PartnerId != 0) ? _context.Partner.FirstOrDefault((Partner d) => d.Id == group5.PartnerId).Naziv : "/");
		}
		List<OtpremaKolicinaSkladista> materijali = await (from d in _context.DokumentStavka
			where (objekatId == 0 || d.Dokument.PartnerId == (int?)objekatId) && (d.Dokument.VrstaDokumenta.Skracenica == "O" || d.Dokument.VrstaDokumenta.Skracenica == "IM") && d.Dokument.DateDoc >= odDatuma && d.Dokument.DateDoc <= doDatuma && (int)d.Dokument.Status == 1
			orderby d.Dokument.DateDoc, d.Dokument.ObjekatId
			group d by new
			{
				d.Dokument.DateDoc,
				d.Dokument.ObjekatId,
				d.ZaliheId
			} into d
			select new OtpremaKolicinaSkladista
			{
				DateDoc = d.Key.DateDoc,
				ObjekatId = d.Key.ObjekatId,
				MaterijalId = d.Key.ZaliheId,
				Kolicina = d.Sum((DokumentStavka d) => d.Kolicina)
			}).ToListAsync();
		foreach (OtpremaKolicinaSkladista group4 in materijali)
		{
			group4.MaterijalNaziv = _context.VrstaZaliha.FirstOrDefault((VrstaZaliha d) => (int?)d.Id == _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group4.MaterijalId).VrstaZalihaId).Naziv + " " + _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group4.MaterijalId).Naziv + " " + (_context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group4.MaterijalId).Marka ?? " ");
			group4.ObjekatNaziv = _context.Objekat.FirstOrDefault((Objekat d) => (int?)d.Id == group4.ObjekatId).Naziv;
			group4.JedMere = _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group4.MaterijalId).JedMere ?? " ";
		}
		if (!materijali.Any())
		{
			return CustomErrorMessage("Nema podataka za prikaz", "OtpremaKupci");
		}
		List<DatumPotraznje> datumPotraznje = await (from d in _context.Dokument
			where (objekatId == 0 || d.PartnerId == (int?)objekatId) && d.VrstaDokumenta.Skracenica == "NO" && d.DateDoc >= odDatuma && d.DateDoc <= doDatuma
			orderby d.DateDoc
			select new DatumPotraznje
			{
				DateDoc = d.DateDoc
			}).ToListAsync();
		List<PotraznjaKolicina> list = await (from d in _context.DokumentStavka
			where (objekatId == 0 || d.Dokument.PartnerId == (int?)objekatId) && d.Dokument.VrstaDokumenta.Skracenica == "NO" && d.Dokument.DateDoc >= odDatuma && d.Dokument.DateDoc <= doDatuma
			orderby d.Dokument.DateDoc
			group d by new
			{
				d.Dokument.DateDoc,
				d.ZaliheId
			} into d
			select new PotraznjaKolicina
			{
				DateDoc = d.Key.DateDoc,
				MaterijalId = d.Key.ZaliheId,
				Kolicina = d.Sum((DokumentStavka d) => d.Kolicina)
			}).ToListAsync();
		foreach (PotraznjaKolicina group3 in list)
		{
			group3.MaterijalNaziv = _context.VrstaZaliha.FirstOrDefault((VrstaZaliha d) => (int?)d.Id == _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group3.MaterijalId).VrstaZalihaId).Naziv + " " + _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group3.MaterijalId).Naziv + " " + (_context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group3.MaterijalId).Marka ?? " ");
			group3.JedMere = _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group3.MaterijalId).JedMere ?? " ";
		}
		resotpremakupci1 = list;
		OtpremaKupciView otpremaKupciView = new OtpremaKupciView();
		otpremaKupciView.DatumPotraznje = datumPotraznje;
		otpremaKupciView.PotraznjaKolicina = list.ToList();
		otpremaKupciView.Otprema = results;
		otpremaKupciView.OtpremaKolicinaSkladista = (from d in materijali
			group d by new { d.DateDoc, d.MaterijalId } into d
			select new OtpremaKolicinaSkladista
			{
				DateDoc = d.Key.DateDoc,
				MaterijalId = d.Key.MaterijalId,
				Kolicina = d.Sum((OtpremaKolicinaSkladista d) => d.Kolicina)
			}).ToList();
		foreach (OtpremaKolicinaSkladista group2 in otpremaKupciView.OtpremaKolicinaSkladista)
		{
			group2.MaterijalNaziv = _context.VrstaZaliha.FirstOrDefault((VrstaZaliha d) => (int?)d.Id == _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group2.MaterijalId).VrstaZalihaId).Naziv + " " + _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group2.MaterijalId).Naziv + " " + (_context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group2.MaterijalId).Marka ?? " ");
			group2.JedMere = _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group2.MaterijalId).JedMere ?? " ";
		}
		ICollection<OtpremaKolicinaSkladista> otpremaKolicinaSkladista = otpremaKupciView.OtpremaKolicinaSkladista;
		resotpremakupci2 = otpremaKolicinaSkladista.ToList();
		otpremaKupciView.OtpremaZaliheKolicina = (from d in materijali
			group d by new { d.MaterijalId } into d
			select new OtpremaZaliheKolicina
			{
				MaterijalId = d.Key.MaterijalId,
				Kolicina = d.Sum((OtpremaKolicinaSkladista d) => d.Kolicina)
			}).ToList();
		foreach (OtpremaZaliheKolicina group in otpremaKupciView.OtpremaZaliheKolicina)
		{
			group.MaterijalNaziv = _context.VrstaZaliha.FirstOrDefault((VrstaZaliha d) => (int?)d.Id == _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group.MaterijalId).VrstaZalihaId).Naziv + " " + _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group.MaterijalId).Naziv + " " + (_context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group.MaterijalId).Marka ?? " ");
			group.JedMere = _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group.MaterijalId).JedMere ?? " ";
		}
		ICollection<OtpremaZaliheKolicina> otpremaZaliheKolicina = otpremaKupciView.OtpremaZaliheKolicina;
		resotpremakupci3 = otpremaZaliheKolicina.ToList();
		base.ViewData["PartnerId"] = _context.Partner.FirstOrDefault((Partner d) => d.Id == objekatId).Naziv;
		return View(otpremaKupciView);
	}

	public IActionResult OtpremaPrevoznici()
	{
		PrimljeniMaterijaliObjekat primljeniMaterijaliObjekat = new PrimljeniMaterijaliObjekat();
		List<SelectListItem> list = new SelectList(from d in _context.Partner
			where (int)d.Tip == 3 || (int)d.Tip == 5 || (int)d.Tip == 6 || (int)d.Tip == 7
			orderby d.Id
			select d, "Id", "Naziv").ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi prevoznika",
			Value = null,
			Selected = true
		});
		base.ViewData["PrevoznikId"] = list;
		list = new SelectList(from d in _context.Vozac.ToList()
			orderby d.Prezime + " " + d.Ime
			select new
			{
				Id = d.Id,
				Naziv = d.Prezime + " " + d.Ime
			}, "Id", "Naziv").ToList();
		list.Insert(0, new SelectListItem
		{
			Text = "Izaberi  vozača",
			Value = null,
			Selected = true
		});
		base.ViewData["VozacId"] = list;
		primljeniMaterijaliObjekat.OdDatuma = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
		primljeniMaterijaliObjekat.DoDatuma = DateTime.Today;
		return View(primljeniMaterijaliObjekat);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public IActionResult OtpremaPrevoznici(PrimljeniMaterijaliObjekat model)
	{
		return RedirectToAction("OtpremaPrevozniciIzvestaj", new { model.ObjekatId, model.VozacId, model.OdDatuma, model.DoDatuma });
	}

	public async Task<IActionResult> OtpremaPrevozniciIzvestaj(int? objekatId, int? vozacId, DateTime odDatuma, DateTime doDatuma)
	{
		List<OtpremaView> list = await (from d in _context.Dokument
			where (d.PartnerId == objekatId || objekatId == (int?)0) && (d.VozacId == vozacId || vozacId == (int?)0) && (d.VrstaDokumenta.Skracenica == "O" || d.VrstaDokumenta.Skracenica == "IM") && d.DateDoc >= odDatuma && d.DateDoc <= doDatuma && (int)d.Status == 1
			orderby d.DateDoc, d.PartnerId, d.PrevoznikId
			group d by new { d.DateDoc, d.PartnerId, d.VozacId } into d
			select new OtpremaView
			{
				DatumOtpreme = d.Key.DateDoc,
				PartnerId = d.Key.PartnerId.GetValueOrDefault(),
				VozacId = d.Key.VozacId.GetValueOrDefault()
			}).ToListAsync();
		if (!list.Any())
		{
			return CustomErrorMessage("Nema podataka za prikaz", "OtpremaPrevozniciIzvestaj");
		}
		foreach (OtpremaView group3 in list)
		{
			group3.PartnerNaziv = ((group3.PartnerId != 0) ? _context.Partner.FirstOrDefault((Partner d) => d.Id == group3.PartnerId).Naziv : "/");
			group3.VozacNaziv = ((group3.VozacId != 0) ? (_context.Vozac.FirstOrDefault((Vozac d) => (int?)d.Id == group3.VozacId).Ime + " " + _context.Vozac.FirstOrDefault((Vozac d) => (int?)d.Id == group3.VozacId).Prezime) : "/");
		}
		IQueryable<OtpremaKolicinaPrevoznik> source = from ds in _context.DokumentStavka
			join d in _context.Dokument on ds.DokumentId equals d.Id
			join vd in _context.VrstaDokumenta on d.VrstaDokumentaId equals vd.Id
			where (d.PartnerId == objekatId || objekatId == (int?)0 || objekatId == null) && (d.VozacId == vozacId || vozacId == (int?)0 || vozacId == null) && (vd.Skracenica == "O" || vd.Skracenica == "IM") && d.DateDoc >= odDatuma && d.DateDoc <= doDatuma && (int)d.Status == 1
			orderby d.DateDoc
			group ds by new { d.DateDoc, d.PartnerId, d.VozacId, ds.ZaliheId } into g
			select new OtpremaKolicinaPrevoznik
			{
				DateDoc = g.Key.DateDoc,
				PrevoznikId = g.Key.PartnerId,
				VozacId = g.Key.VozacId,
				MaterijalId = g.Key.ZaliheId,
				Kolicina = g.Sum((DokumentStavka d) => d.Kolicina)
			};
		OtpremaPrevozniciView otpremaPrevozniciView = new OtpremaPrevozniciView();
		otpremaPrevozniciView.Otprema = list;
		otpremaPrevozniciView.OtpremaKolicinaPrevoznik = source.ToList();
		foreach (OtpremaKolicinaPrevoznik group2 in otpremaPrevozniciView.OtpremaKolicinaPrevoznik)
		{
			group2.MaterijalNaziv = _context.VrstaZaliha.FirstOrDefault((VrstaZaliha d) => (int?)d.Id == _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group2.MaterijalId).VrstaZalihaId).Naziv + " " + _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group2.MaterijalId).Naziv + " " + (_context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group2.MaterijalId).Marka ?? " ");
			group2.PrevoznikNaziv = ((group2.PrevoznikId != 0) ? _context.Partner.FirstOrDefault((Partner d) => (int?)d.Id == group2.PrevoznikId).Naziv : "/");
			group2.VozacNaziv = ((group2.VozacId != 0 && group2.VozacId.HasValue) ? (_context.Vozac.SingleOrDefault((Vozac d) => (int?)d.Id == group2.VozacId).Ime + " " + _context.Vozac.SingleOrDefault((Vozac d) => (int?)d.Id == group2.VozacId).Prezime) : "/");
			group2.JedMere = _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group2.MaterijalId).JedMere ?? " ";
		}
		if (!source.Any())
		{
			return CustomErrorMessage("Nema podataka za prikaz", "OtpremaPrevoznici");
		}
		otpremaPrevozniciView.OtpremaZaliheKolicina = (from d in source
			group d by new { d.MaterijalId } into d
			select new OtpremaZaliheKolicina
			{
				MaterijalId = d.Key.MaterijalId,
				Kolicina = d.Sum((OtpremaKolicinaPrevoznik d) => d.Kolicina)
			}).ToList();
		foreach (OtpremaZaliheKolicina group in otpremaPrevozniciView.OtpremaZaliheKolicina)
		{
			group.MaterijalNaziv = _context.VrstaZaliha.FirstOrDefault((VrstaZaliha d) => (int?)d.Id == _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group.MaterijalId).VrstaZalihaId).Naziv + " " + _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group.MaterijalId).Naziv + " " + (_context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group.MaterijalId).Marka ?? " ");
			group.JedMere = _context.Zalihe.FirstOrDefault((Zalihe d) => d.Id == group.MaterijalId).JedMere ?? " ";
		}
		if (objekatId != 0)
		{
			base.ViewData["PrevoznikId"] = _context.Partner.FirstOrDefault((Partner d) => (int?)d.Id == objekatId).Naziv;
		}
		else
		{
			base.ViewData["PrevoznikId"] = "Svi prevoznici";
		}
		if (vozacId != 0 && vozacId.HasValue)
		{
			base.ViewData["VozacId"] = _context.Vozac.SingleOrDefault((Vozac d) => (int?)d.Id == vozacId).Ime + " " + _context.Vozac.SingleOrDefault((Vozac d) => (int?)d.Id == vozacId).Prezime;
		}
		else
		{
			base.ViewData["VozacId"] = "Svi vozači";
		}
		return View(otpremaPrevozniciView);
	}

	public IActionResult CustomErrorMessage(string e, string url, string c = "Izvestaji")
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

	public string GetNazivPartnera(int? id)
	{
		if (!id.HasValue)
		{
			return "";
		}
		return _context.Partner.FirstOrDefault((Partner d) => (int?)d.Id == id).Naziv;
	}

	public IActionResult DownloadExcelPrijemDocument()
	{
		string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
		string fileDownloadName = "prijem-" + DateTime.Now.ToString() + ".xlsx";
		try
		{
			using XLWorkbook xLWorkbook = new XLWorkbook();
			IXLWorksheet iXLWorksheet = xLWorkbook.Worksheets.Add("Prijem");
			iXLWorksheet.Cell(1, 1).Value = prijemNaziv;
			iXLWorksheet.Cell(3, 1).Value = "Datum";
			iXLWorksheet.Cell(3, 2).Value = "Partner";
			iXLWorksheet.Cell(3, 3).Value = "Prevoznik";
			iXLWorksheet.Cell(3, 4).Value = "MaterijalNaziv";
			iXLWorksheet.Cell(3, 5).Value = "Kolicina";
			iXLWorksheet.Cell(3, 6).Value = "JedMere";
			List<MaterijaliParametri> list = resprijem1;
			for (int i = 1; i <= list.Count(); i++)
			{
				iXLWorksheet.Cell(i + 5, 1).Value = list[i - 1].DateDoc;
				iXLWorksheet.Column(1).AdjustToContents();
				iXLWorksheet.Cell(i + 5, 2).Value = list[i - 1].PartnerNaziv;
				iXLWorksheet.Column(2).AdjustToContents();
				iXLWorksheet.Cell(i + 5, 3).Value = list[i - 1].PrevoznikNaziv;
				iXLWorksheet.Column(3).AdjustToContents();
				iXLWorksheet.Cell(i + 5, 4).Value = list[i - 1].MaterijalNaziv;
				iXLWorksheet.Column(4).AdjustToContents();
				iXLWorksheet.Cell(i + 5, 5).Value = list[i - 1].Kolicina;
				iXLWorksheet.Column(5).AdjustToContents();
				iXLWorksheet.Cell(i + 5, 6).Value = list[i - 1].JedMere;
				iXLWorksheet.Column(6).AdjustToContents();
			}
			IXLWorksheet iXLWorksheet2 = xLWorkbook.Worksheets.Add("Ukupan prijem");
			iXLWorksheet2.Cell(1, 1).Value = "MaterijalNaziv";
			iXLWorksheet2.Cell(1, 2).Value = "Kolicina";
			iXLWorksheet2.Cell(1, 3).Value = "JedMere";
			List<MaterijalKolicina> list2 = resprijem2;
			for (int j = 1; j <= list2.Count(); j++)
			{
				iXLWorksheet2.Cell(j + 1, 1).Value = list2[j - 1].MaterijalNaziv;
				iXLWorksheet2.Column(1).AdjustToContents();
				iXLWorksheet2.Cell(j + 1, 2).Value = list2[j - 1].Kolicina;
				iXLWorksheet2.Column(2).AdjustToContents();
				iXLWorksheet2.Cell(j + 1, 3).Value = list2[j - 1].JedMere;
				iXLWorksheet2.Column(3).AdjustToContents();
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

	public IActionResult DownloadExcelOtpremaDocument()
	{
		string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
		string fileDownloadName = "otprema-" + DateTime.Now.ToString() + ".xlsx";
		try
		{
			using XLWorkbook xLWorkbook = new XLWorkbook();
			IXLWorksheet iXLWorksheet = xLWorkbook.Worksheets.Add("otprema");
			iXLWorksheet.Cell(1, 1).Value = "Datum";
			iXLWorksheet.Cell(1, 2).Value = "Kupac/Gradilište/Skladište";
			iXLWorksheet.Cell(1, 3).Value = "MaterijalNaziv";
			iXLWorksheet.Cell(1, 4).Value = "Kolicina";
			iXLWorksheet.Cell(1, 5).Value = "JedMere";
			List<OtpremaMaterijali> list = resotprema1;
			for (int i = 1; i <= list.Count(); i++)
			{
				iXLWorksheet.Cell(i + 1, 1).Value = list[i - 1].DatumOtpreme;
				iXLWorksheet.Column(1).AdjustToContents();
				iXLWorksheet.Cell(i + 1, 2).Value = list[i - 1].PartnerNaziv;
				iXLWorksheet.Column(2).AdjustToContents();
				iXLWorksheet.Cell(i + 1, 3).Value = list[i - 1].MaterijalNaziv;
				iXLWorksheet.Column(3).AdjustToContents();
				iXLWorksheet.Cell(i + 1, 4).Value = list[i - 1].Kolicina;
				iXLWorksheet.Column(4).AdjustToContents();
				iXLWorksheet.Cell(i + 1, 5).Value = list[i - 1].JedMere;
				iXLWorksheet.Column(5).AdjustToContents();
			}
			IXLWorksheet iXLWorksheet2 = xLWorkbook.Worksheets.Add("Zbirna otprema");
			iXLWorksheet2.Cell(1, 1).Value = "MaterijalNaziv";
			iXLWorksheet2.Cell(1, 2).Value = "Kolicina";
			iXLWorksheet2.Cell(1, 3).Value = "JedMere";
			List<OtpremaMaterijaliZbirno> source = resotprema2;
			for (int j = 1; j <= source.Count(); j++)
			{
				iXLWorksheet2.Cell(j + 1, 1).Value = list[j - 1].MaterijalNaziv;
				iXLWorksheet2.Column(1).AdjustToContents();
				iXLWorksheet2.Cell(j + 1, 2).Value = list[j - 1].Kolicina;
				iXLWorksheet2.Column(2).AdjustToContents();
				iXLWorksheet2.Cell(j + 1, 3).Value = list[j - 1].JedMere;
				iXLWorksheet2.Column(3).AdjustToContents();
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

	public IActionResult DownloadExcelOtpremaKupciDocument()
	{
		string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
		string fileDownloadName = "otpremakupci-" + DateTime.Now.ToString() + ".xlsx";
		try
		{
			using XLWorkbook xLWorkbook = new XLWorkbook();
			IXLWorksheet iXLWorksheet = xLWorkbook.Worksheets.Add("Potražnja i isporuka");
			iXLWorksheet.Cell(1, 1).Value = "Potražnja kupca";
			iXLWorksheet.Cell(3, 1).Value = "Datum";
			iXLWorksheet.Cell(3, 2).Value = "Proizvod/Materijal";
			iXLWorksheet.Cell(3, 3).Value = "Količina";
			iXLWorksheet.Cell(3, 4).Value = "Jed. mere";
			List<PotraznjaKolicina> list = resotpremakupci1;
			for (int i = 1; i <= resotpremakupci1.Count(); i++)
			{
				iXLWorksheet.Cell(i + 5, 1).Value = list[i - 1].DateDoc;
				iXLWorksheet.Column(1).AdjustToContents();
				iXLWorksheet.Cell(i + 5, 2).Value = list[i - 1].MaterijalNaziv;
				iXLWorksheet.Column(2).AdjustToContents();
				iXLWorksheet.Cell(i + 5, 3).Value = list[i - 1].Kolicina;
				iXLWorksheet.Column(3).AdjustToContents();
				iXLWorksheet.Cell(i + 5, 4).Value = list[i - 1].JedMere;
				iXLWorksheet.Column(4).AdjustToContents();
			}
			IXLWorksheet iXLWorksheet2 = xLWorkbook.Worksheets.Add("Isporuka");
			iXLWorksheet2.Cell(1, 1).Value = "Isporučene zalihe za kupca";
			iXLWorksheet2.Cell(3, 1).Value = "Datum";
			iXLWorksheet2.Cell(3, 2).Value = "Proizvod/Materijal";
			iXLWorksheet2.Cell(3, 3).Value = "Količina";
			iXLWorksheet2.Cell(3, 4).Value = "Jed. mere";
			List<OtpremaKolicinaSkladista> list2 = resotpremakupci2;
			for (int j = 1; j <= resotpremakupci2.Count(); j++)
			{
				iXLWorksheet2.Cell(j + 5, 1).Value = list2[j - 1].DateDoc;
				iXLWorksheet2.Column(1).AdjustToContents();
				iXLWorksheet2.Cell(j + 5, 2).Value = list2[j - 1].MaterijalNaziv;
				iXLWorksheet2.Column(2).AdjustToContents();
				iXLWorksheet2.Cell(j + 5, 3).Value = list2[j - 1].Kolicina;
				iXLWorksheet2.Column(3).AdjustToContents();
				iXLWorksheet2.Cell(j + 5, 4).Value = list2[j - 1].JedMere;
				iXLWorksheet2.Column(4).AdjustToContents();
			}
			IXLWorksheet iXLWorksheet3 = xLWorkbook.Worksheets.Add("Ukupna isporuka");
			iXLWorksheet3.Cell(1, 1).Value = "Ukupna isporuka za kupca";
			iXLWorksheet3.Cell(3, 1).Value = "Proizvod/Materijal";
			iXLWorksheet3.Cell(3, 2).Value = "Količina";
			iXLWorksheet3.Cell(3, 3).Value = "Jed. mere";
			List<OtpremaZaliheKolicina> list3 = resotpremakupci3;
			for (int k = 1; k <= resotpremakupci3.Count(); k++)
			{
				iXLWorksheet3.Cell(k + 5, 1).Value = list3[k - 1].MaterijalNaziv;
				iXLWorksheet3.Column(1).AdjustToContents();
				iXLWorksheet3.Cell(k + 5, 2).Value = list3[k - 1].Kolicina;
				iXLWorksheet3.Column(2).AdjustToContents();
				iXLWorksheet3.Cell(k + 5, 3).Value = list3[k - 1].JedMere;
				iXLWorksheet3.Column(3).AdjustToContents();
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
