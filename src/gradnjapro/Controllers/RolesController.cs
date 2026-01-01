// gradnjapro.Controllers.RolesController
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using gradnjapro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "SuperAdmin")]
public class RolesController : Controller
{
	private readonly ApplicationDbContext _context;

	public RolesController(ApplicationDbContext context)
	{
		_context = context;
	}

	public IActionResult Create()
	{
		return View();
	}

	[HttpPost]
	public IActionResult Create(IFormCollection collection)
	{
		try
		{
			_context.Roles.Add(new ApplicationRole
			{
				Name = collection["RoleName"],
				NormalizedName = collection["RoleName"].ToString().ToUpper()
			});
			_context.SaveChanges();
			base.ViewBag.ResultMessage = "Pravilo pristupa je uspešno kreirano !";
			return RedirectToAction("Index");
		}
		catch
		{
			return View();
		}
	}

	public IActionResult Index()
	{
		List<ApplicationRole> model = _context.Roles.ToList();
		return View(model);
	}

	public async Task<IActionResult> Delete(string id)
	{
		if (id == null)
		{
			return NotFound();
		}
		ApplicationRole applicationRole = await _context.Roles.SingleOrDefaultAsync((ApplicationRole r) => r.Id == id);
		if (applicationRole == null)
		{
			return NotFound();
		}
		return View(applicationRole);
	}

	[HttpPost]
	[ActionName("Delete")]
	[ValidateAntiForgeryToken]
	public IActionResult DeleteConfirmed(string id)
	{
		ApplicationRole entity = _context.Roles.Where((ApplicationRole r) => r.Id == id).SingleOrDefault();
		_context.Roles.Remove(entity);
		_context.SaveChanges();
		return RedirectToAction("Index");
	}

	public IActionResult Edit(string id)
	{
		if (id == null)
		{
			return NotFound();
		}
		ApplicationRole applicationRole = _context.Roles.Where((ApplicationRole r) => r.Id == id).SingleOrDefault();
		if (applicationRole == null)
		{
			return NotFound();
		}
		return View(applicationRole);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit([Bind(new string[] { "Id,Name" })] ApplicationRole model)
	{
		try
		{
			ApplicationRole applicationRole = _context.Roles.FirstOrDefault((ApplicationRole r) => r.Id == model.Id);
			applicationRole.Name = model.Name;
			applicationRole.NormalizedName = model.Name.ToUpper();
			_context.Entry(applicationRole).State = EntityState.Modified;
			await _context.SaveChangesAsync();
			return RedirectToAction("Index");
		}
		catch
		{
			return View();
		}
	}
}
