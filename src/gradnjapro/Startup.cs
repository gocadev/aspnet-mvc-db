using System;
using System.Globalization;
using gradnjapro.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

public class Startup
{
	public IConfiguration Configuration { get; }

	public Startup(IConfiguration configuration)
	{
		Configuration = configuration;
	}

	public void ConfigureServices(IServiceCollection services)
	{
		services.AddRazorPages().AddRazorRuntimeCompilation();
		services.Configure(delegate (RequestLocalizationOptions options)
		{
			CultureInfo[] array = new CultureInfo[1]
			{
				new CultureInfo("Sr-Latn")
			};
			options.DefaultRequestCulture = new RequestCulture("Sr-Latn", "Sr-Latn");
			options.SupportedCultures = array;
			options.SupportedUICultures = array;
			options.AddInitialRequestCultureProvider(new CustomRequestCultureProvider(async (HttpContext context) => new ProviderCultureResult("Sr-Latn")));
		});
		services.AddDbContext<ApplicationDbContext>(delegate (DbContextOptionsBuilder options)
		{
			options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"));
		});
		services.AddIdentity<ApplicationUser, ApplicationRole>().AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultUI();
		services.ConfigureApplicationCookie(delegate (CookieAuthenticationOptions options)
		{
			options.AccessDeniedPath = "/Account/AccessDenied";
			options.Cookie.Name = "GradnjaProCookie";
			options.Cookie.HttpOnly = true;
			options.LoginPath = "/Account/Login";
			options.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
			options.SlidingExpiration = true;
			options.ExpireTimeSpan = TimeSpan.FromMinutes(30.0);
		});
		services.AddControllersWithViews();
	}

	public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ApplicationDbContext appContext, UserManager<ApplicationUser> userManager)
	{
		CultureInfo cultureInfo = new CultureInfo("Sr-Latn");
		CultureInfo[] array = new CultureInfo[1] { cultureInfo };
		DateTimeFormatInfo dateTimeFormatInfo2 = (cultureInfo.DateTimeFormat = new DateTimeFormatInfo
		{
			ShortDatePattern = "dd/MM/yyyy",
			LongDatePattern = "dd/MM/yyyy hh:mm:ss tt"
		});
		app.UseRequestLocalization(new RequestLocalizationOptions
		{
			DefaultRequestCulture = new RequestCulture(cultureInfo),
			SupportedCultures = array,
			SupportedUICultures = array
		});
		if (env.IsDevelopment())
		{
			app.UseDeveloperExceptionPage();
		}
		else
		{
			app.UseExceptionHandler("/error");
		}
		app.UseHttpsRedirection();
		app.UseStaticFiles();
		app.UseRouting();
		app.UseAuthentication();
		app.UseAuthorization();
		app.UseEndpoints(delegate (IEndpointRouteBuilder endpoints)
		{
			endpoints.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
		});
		DbInitializer dbInitializer = new DbInitializer(appContext, userManager);
		dbInitializer.InitializeApp().GetAwaiter().GetResult();
	}
}