// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.Zalihe
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gradnjapro.Models
{
  public class Zalihe
  {
    public int Id { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [MaxLength(50)]
    public string Naziv { get; set; }

    [MaxLength(20)]
    public string Marka { get; set; }

    [MaxLength(100)]
    public string Opis { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [Display(Name = "Jedinica mere")]
    [MaxLength(10)]
    public string JedMere { get; set; }

    [DisplayFormat(DataFormatString = "{0:N2}")]
    public double? Cena { get; set; }

    [Display(Name = "Vrsta zaliha")]
    public int? VrstaZalihaId { get; set; }

    [ForeignKey("VrstaZalihaId")]
    public virtual VrstaZaliha VrstaZaliha { get; set; }

    public virtual ICollection<gradnjapro.Models.DokumentStavka> DokumentStavka { get; set; }

    public virtual ICollection<gradnjapro.Models.ObjekatZalihe> ObjekatZalihe { get; set; }

    public virtual ICollection<Receptura> Recepture { get; set; }

    public virtual ICollection<RecepturaStavka> RecepturaStavke { get; set; }
  }
}
