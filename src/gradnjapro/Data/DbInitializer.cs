// gradnjapro.Data.DbInitializer
using System.Linq;
using System.Threading.Tasks;
using gradnjapro.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

public class DbInitializer
{
	private readonly ApplicationDbContext _context;

	private readonly UserManager<ApplicationUser> _userManager;

	public DbInitializer(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
	{
		_context = context;
		_userManager = userManager;
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task InitializeApp()
	{
		ApplicationRole entity = new ApplicationRole
		{
			Name = "UserAdministrator",
			NormalizedName = "USERADMINISTRATOR"
		};
		if (!_context.Roles.Any())
		{
			_context.Roles.Add(entity);
			_context.SaveChanges();
		}
		if (!_context.ApplicationUser.Any())
		{
			ApplicationUser appUser = new ApplicationUser
			{
				UserName = "goca",
				Email = "maksimovic.gordana@gmail.com",
				FirstName = "Gordana",
				LastName = "Maksimovic",
				LockoutEnabled = false,
				Status = MemberStatus.Approved
			};
			string password = "Walker@Sky1220";
			await _userManager.CreateAsync(appUser, password);
			await _context.ApplicationUser.AddAsync(appUser);
			_context.SaveChanges();
		}
		if (!_context.ApplicationUserRole.Any())
		{
			ApplicationUserRole applicationUserRole = new ApplicationUserRole();
			applicationUserRole.RoleId = _context.ApplicationRole.Where((ApplicationRole r) => r.Name == "UserAdministrator").Single().Id;
			applicationUserRole.UserId = _context.ApplicationUser.Where((ApplicationUser r) => r.UserName == "goca").Single().Id;
			ApplicationUserRole entity2 = applicationUserRole;
			_context.ApplicationUserRole.Add(entity2);
		}
		if (!_context.VrstaZaliha.Any())
		{
			VrstaZaliha[] array = new VrstaZaliha[3]
			{
				new VrstaZaliha
				{
					Naziv = "Krečnjački"
				},
				new VrstaZaliha
				{
					Naziv = "Eruptivni"
				},
				new VrstaZaliha
				{
					Naziv = "Prirodni"
				}
			};
			VrstaZaliha[] array2 = array;
			foreach (VrstaZaliha entity3 in array2)
			{
				_context.VrstaZaliha.Add(entity3);
			}
		}
		if (!_context.VrstaDokumenta.Any())
		{
			VrstaDokumenta[] array3 = new VrstaDokumenta[9]
			{
				new VrstaDokumenta
				{
					Naziv = "Početno stanje",
					Skracenica = "PS",
					Stanje = PromenaStanja.Pocetno_stanje,
					Cena = PromenaCene.Pocetno_stanje
				},
				new VrstaDokumenta
				{
					Naziv = "Prijemnica",
					Skracenica = "P",
					Stanje = PromenaStanja.Povecati,
					Cena = PromenaCene.Prosecna
				},
				new VrstaDokumenta
				{
					Naziv = "Predajnica",
					Skracenica = "PP",
					Stanje = PromenaStanja.Smanjiti,
					Cena = PromenaCene.Nema_promene
				},
				new VrstaDokumenta
				{
					Naziv = "Otpremnica",
					Skracenica = "O",
					Stanje = PromenaStanja.Smanjiti,
					Cena = PromenaCene.Nema_promene
				},
				new VrstaDokumenta
				{
					Naziv = "Trebovanje",
					Skracenica = "T",
					Stanje = PromenaStanja.Smanjiti,
					Cena = PromenaCene.Nema_promene
				},
				new VrstaDokumenta
				{
					Naziv = "Proizvodni nalog",
					Skracenica = "PS",
					Stanje = PromenaStanja.Nema_promene,
					Cena = PromenaCene.Nema_promene
				},
				new VrstaDokumenta
				{
					Naziv = "Nalog za otpremu",
					Skracenica = "NO",
					Stanje = PromenaStanja.Nema_promene,
					Cena = PromenaCene.Nema_promene
				},
				new VrstaDokumenta
				{
					Naziv = "Narudzbenica",
					Skracenica = "N",
					Stanje = PromenaStanja.Nema_promene,
					Cena = PromenaCene.Nema_promene
				},
				new VrstaDokumenta
				{
					Naziv = "Receptura",
					Skracenica = "R",
					Stanje = PromenaStanja.Nema_promene,
					Cena = PromenaCene.Nema_promene
				}
			};
			VrstaDokumenta[] array4 = array3;
			foreach (VrstaDokumenta entity4 in array4)
			{
				_context.VrstaDokumenta.Add(entity4);
			}
		}
		_context.SaveChanges();
	}
}
