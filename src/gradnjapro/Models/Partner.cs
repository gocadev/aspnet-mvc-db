// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.Partner
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gradnjapro.Models
{
  public class Partner
  {
    public int Id { get; set; }

    [Required(ErrorMessage = "Obavezan unos.")]
    [MaxLength(50)]
    public string Naziv { get; set; }

    [Required(ErrorMessage = "Obavezan unos.")]
    public TipPartnera Tip { get; set; }

    [MaxLength(100)]
    public string Adresa { get; set; }

    [MaxLength(20)]
    public string PIB { get; set; }

    [MaxLength(30)]
    [Display(Name = "Tekući račun")]
    public string TekuciRacun { get; set; }

    [Display(Name = "Matični broj")]
    [MaxLength(30)]
    public string MB { get; set; }

    [MaxLength(100)]
    public string Napomena { get; set; }

    public virtual ICollection<Dokument> DokumentPartner { get; set; }

    [InverseProperty("Prevoznik")]
    [NotMapped]
    public virtual ICollection<Dokument> DokumentPrevoznik { get; set; }

    public virtual ICollection<gradnjapro.Models.ProizvodniNalog> ProizvodniNalog { get; set; }
  }
}
