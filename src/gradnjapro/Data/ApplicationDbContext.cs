using gradnjapro.Models;
using gradnjapro.Models.ReportViewModels;
using gradnjapro.Models.ReportViewModels.PrimljeniMaterijali;
using gradnjapro.Models.ReportViewModels.PrimljenjiMaterijali;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
{
	public DbSet<ApplicationUser> ApplicationUser { get; set; }

	public DbSet<ApplicationRole> ApplicationRole { get; set; }

	public DbSet<ApplicationUserRole> ApplicationUserRole { get; set; }

	public DbSet<ApplicationRoleClaims> ApplicationRoleClaims { get; set; }

	public DbSet<ApplicationUserClaims> ApplicationUserClaims { get; set; }

	public DbSet<ApplicationUserLogins> ApplicationUserLogins { get; set; }

	public DbSet<ApplicationUserTokens> ApplicationUserTokens { get; set; }

	public DbSet<VrstaDokumenta> VrstaDokumenta { get; set; }

	public DbSet<VrstaZaliha> VrstaZaliha { get; set; }

	public DbSet<Zalihe> Zalihe { get; set; }

	public DbSet<Partner> Partner { get; set; }

	public DbSet<Objekat> Objekat { get; set; }

	public DbSet<Dokument> Dokument { get; set; }

	public DbSet<DokumentStavka> DokumentStavka { get; set; }

	public DbSet<ObjekatZalihe> ObjekatZalihe { get; set; }

	public DbSet<Tarife> Tarife { get; set; }

	public DbSet<Receptura> Receptura { get; set; }

	public DbSet<RecepturaStavka> RecepturaStavka { get; set; }

	public DbSet<ProizvodniNalog> ProizvodniNalog { get; set; }

	public DbSet<ProizvodniNalogStavka> ProizvodniNalogStavka { get; set; }

	public DbSet<Popis> Popis { get; set; }

	public DbSet<PopisStavke> PopisStavke { get; set; }

	public DbSet<Vozilo> Vozila { get; set; }

	public DbSet<Vozac> Vozac { get; set; }

	public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
		: base((DbContextOptions)options)
	{
	}

	public ApplicationDbContext()
	{
	}

	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);
		builder.Entity<Dokument>().HasMany((Dokument c) => c.DokumentStavka).WithOne((DokumentStavka c) => c.Dokument)
			.HasForeignKey((DokumentStavka c) => c.DokumentId);
		builder.Entity<Receptura>().HasMany((Receptura c) => c.RecepturaStavke).WithOne((RecepturaStavka c) => c.Receptura)
			.HasForeignKey((RecepturaStavka c) => c.RecepturaId);
		builder.Entity<ProizvodniNalog>().HasMany((ProizvodniNalog c) => c.ProizvodniNalogStavke).WithOne((ProizvodniNalogStavka c) => c.ProizvodniNalog)
			.HasForeignKey((ProizvodniNalogStavka c) => c.ProizvodniNalogId);
		builder.Entity<ApplicationRole>().HasMany((ApplicationRole e) => e.UserRoles).WithOne()
			.HasForeignKey((ApplicationUserRole e) => e.RoleId)
			.IsRequired()
			.OnDelete(DeleteBehavior.Cascade);
		builder.Entity<ApplicationUser>().HasMany((ApplicationUser e) => e.UserRoles).WithOne("User")
			.HasForeignKey((ApplicationUserRole e) => e.UserId)
			.IsRequired()
			.OnDelete(DeleteBehavior.Cascade);
		builder.Entity<ApplicationRole>().HasMany((ApplicationRole e) => e.UserRoles).WithOne("Role")
			.HasForeignKey((ApplicationUserRole e) => e.RoleId)
			.IsRequired()
			.OnDelete(DeleteBehavior.Cascade);
		builder.Entity(delegate (EntityTypeBuilder<ApplicationUser> b)
		{
			b.Property((ApplicationUser u) => u.UserName).HasMaxLength(30);
			b.Property((ApplicationUser u) => u.NormalizedUserName).HasMaxLength(30);
			b.Property((ApplicationUser u) => u.Email).HasMaxLength(50);
			b.Property((ApplicationUser u) => u.NormalizedEmail).HasMaxLength(50);
			b.Property((ApplicationUser u) => u.PhoneNumber).HasMaxLength(30);
			b.Property((ApplicationUser u) => u.PhoneNumberConfirmed).HasMaxLength(30);
			b.Property((ApplicationUser u) => u.SecurityStamp).HasMaxLength(128);
			b.Property((ApplicationUser u) => u.ConcurrencyStamp).HasMaxLength(128);
			b.Property((ApplicationUser u) => u.PasswordHash).HasMaxLength(128);
			b.Property((ApplicationUser u) => u.Id).HasMaxLength(128);
		});
		builder.Entity(delegate (EntityTypeBuilder<ApplicationRole> b)
		{
			b.Property((ApplicationRole u) => u.Id).HasMaxLength(128);
			b.Property((ApplicationRole u) => u.Name).HasMaxLength(50);
			b.Property((ApplicationRole u) => u.NormalizedName).HasMaxLength(50);
			b.Property((ApplicationRole u) => u.ConcurrencyStamp).HasMaxLength(128);
		});
		builder.Entity(delegate (EntityTypeBuilder<ApplicationUserRole> b)
		{
			b.Property((ApplicationUserRole u) => u.UserId).HasMaxLength(128);
			b.Property((ApplicationUserRole u) => u.RoleId).HasMaxLength(128);
		});
		builder.Entity(delegate (EntityTypeBuilder<ApplicationRoleClaims> b)
		{
			b.Property((ApplicationRoleClaims u) => u.ClaimType).HasMaxLength(128);
			b.Property((ApplicationRoleClaims u) => u.RoleId).HasMaxLength(128);
			b.Property((ApplicationRoleClaims u) => u.ClaimValue).HasMaxLength(128);
		});
		builder.Entity(delegate (EntityTypeBuilder<ApplicationUserClaims> b)
		{
			b.Property((ApplicationUserClaims u) => u.ClaimType).HasMaxLength(128);
			b.Property((ApplicationUserClaims u) => u.UserId).HasMaxLength(128);
			b.Property((ApplicationUserClaims u) => u.ClaimValue).HasMaxLength(128);
		});
		builder.Entity(delegate (EntityTypeBuilder<ApplicationUserLogins> b)
		{
			b.Property((ApplicationUserLogins u) => u.LoginProvider).HasMaxLength(128);
			b.Property((ApplicationUserLogins u) => u.UserId).HasMaxLength(128);
			b.Property((ApplicationUserLogins u) => u.ProviderDisplayName).HasMaxLength(128);
			b.Property((ApplicationUserLogins u) => u.ProviderKey).HasMaxLength(128);
		});
		builder.Entity(delegate (EntityTypeBuilder<ApplicationUserTokens> b)
		{
			b.Property((ApplicationUserTokens u) => u.LoginProvider).HasMaxLength(128);
			b.Property((ApplicationUserTokens u) => u.UserId).HasMaxLength(128);
			b.Property((ApplicationUserTokens u) => u.Name).HasMaxLength(128);
			b.Property((ApplicationUserTokens u) => u.Value).HasMaxLength(128);
		});
		builder.Entity(delegate (EntityTypeBuilder<PrimljeniMaterijaliObjekat> b)
		{
			b.HasNoKey();
			b.ToView("Views_Izvestaji__PrimljeniMaterijali_Prijem");
		});
		builder.Entity(delegate (EntityTypeBuilder<MaterijaliParametri> b)
		{
			b.HasNoKey();
		});
		builder.Entity(delegate (EntityTypeBuilder<PrimljeniMaterijali> b)
		{
			b.HasNoKey();
			b.ToView("Views_Izvestaj_PrijemIzvestaj_Index");
		});
		builder.Entity(delegate (EntityTypeBuilder<PromeneZaliheView> b)
		{
			b.HasNoKey();
			b.ToView("Views_DokumentStavke_PromeneZaliheView");
		});
		builder.Entity<Popis>().HasMany((Popis c) => c.PopisStavke).WithOne((PopisStavke c) => c.Popis)
			.HasForeignKey((PopisStavke c) => c.PopisId);
		builder.Entity<Zalihe>().HasOne((Zalihe c) => c.VrstaZaliha).WithMany((VrstaZaliha c) => c.Zalihe)
			.HasForeignKey((Zalihe c) => c.VrstaZalihaId)
			.IsRequired(required: false);
	}
}