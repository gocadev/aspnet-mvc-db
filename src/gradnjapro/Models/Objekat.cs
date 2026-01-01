// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.Objekat
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gradnjapro.Models
{
  public class Objekat
  {
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [MaxLength(50)]
    public string Naziv { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    public TipObjekta Tip { get; set; }

    [MaxLength(100)]
    public string Opis { get; set; }

    [MaxLength(100)]
    public string Adresa { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    public TipCene VrstaCene { get; set; }

    public virtual ICollection<Dokument> DokumentSkladiste { get; set; }

    public virtual ICollection<gradnjapro.Models.ObjekatZalihe> ObjekatZalihe { get; set; }

    public virtual ICollection<ProizvodniNalog> NalogMaterijal { get; set; }

    [InverseProperty("ObjekatProizvod")]
    public virtual ICollection<ProizvodniNalog> NalogProizvod { get; set; }
  }
}
