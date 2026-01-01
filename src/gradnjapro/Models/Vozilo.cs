// gradnjapro.Models.Vozilo
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using gradnjapro.Models;

public class Vozilo
{
	[Key]
	public int Id { get; set; }

	[Required(ErrorMessage = "Obevazan unos.")]
	[MaxLength(50)]
	public string Naziv { get; set; }

	public TipVozila Tip { get; set; }

	[MaxLength(100)]
	public string Opis { get; set; }

	[Required(ErrorMessage = "Obevazan unos.")]
	[MaxLength(15)]
	public string RegBroj { get; set; }

	public virtual ICollection<Dokument> DokumentVozilo { get; set; }
}

public enum TipVozila
{
	Putarska,
	Kamion,
	Prikljucna,
	Pickup,
	Kamion_sa_dizalicom,
	Traktor,
	Valjak,
	Utovarivac,
	Putnicko
}
