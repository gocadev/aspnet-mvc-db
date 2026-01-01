// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.PopisStavke
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gradnjapro.Models
{
  public class PopisStavke
  {
    [Key]
    public int Id { get; set; }

    public int? PopisId { get; set; }

    [Display(Name = "Redni broj")]
    public int? Stavka { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [Display(Name = "Zalihe")]
    public int ZaliheId { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [DisplayFormat(DataFormatString = "{0:N2}")]
    [Display(Name = "Stanje u magacinu")]
    public double Kolicina { get; set; }

    [MaxLength(20)]
    public string JedMere { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [DisplayFormat(DataFormatString = "{0:N2}")]
    [Display(Name = "Stanje na popisu")]
    public double KolicinaP { get; set; }

    [ForeignKey("ZaliheId")]
    public virtual Zalihe Zalihe { get; set; }

    [ForeignKey("PopisId")]
    public virtual Popis Popis { get; set; }
  }
}
