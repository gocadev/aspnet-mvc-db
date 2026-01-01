// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ProizvodniNalogStavka
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gradnjapro.Models
{
  public class ProizvodniNalogStavka
  {
    [Key]
    public int Id { get; set; }

    public int? ProizvodniNalogId { get; set; }

    [Display(Name = "Redni broj")]
    public int? Stavka { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    public int MaterijalId { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:F2}")]
    public double Kolicina { get; set; }

    [Display(Name = "Jed.mere")]
    [MaxLength(10)]
    public string JedMere { get; set; }

    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:N2}")]
    [Display(Name = "Prosečna cena")]
    public double Cena { get; set; }

    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:N2}")]
    [Display(Name = "Škart")]
    public double Skart { get; set; }

    [ForeignKey("MaterijalId")]
    public virtual Zalihe Zalihe { get; set; }

    [ForeignKey("ProizvodniNalogId")]
    public virtual ProizvodniNalog ProizvodniNalog { get; set; }
  }
}
