// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ProizvodniNalogViewModels.ProizvodniNalogStavkeView
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ProizvodniNalogViewModels
{
  public class ProizvodniNalogStavkeView
  {
    public int Id { get; set; }

    public int? ProizvodniNalogId { get; set; }

    [Display(Name = "Redni broj")]
    public int? Stavka { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [Display(Name = "Materijal")]
    public int MaterijalId { get; set; }

    [Required(ErrorMessage = "Naziv")]
    public string Naziv { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:F2}")]
    [Display(Name = "Količina")]
    public double Kolicina { get; set; }

    [Display(Name = "Jed.mere")]
    [MaxLength(10)]
    public string JedMere { get; set; }

    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:N2}")]
    [Display(Name = "Prosečna cena")]
    public double Cena { get; set; }

    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:F2}")]
    [Display(Name = "Škart")]
    public double Skart { get; set; }

    [Display(Name = "Vrednost")]
    [DefaultValue(0)]
    [DisplayFormat(DataFormatString = "{0:N2}")]
    public double Vrednost { get; set; }

    public virtual Zalihe Zalihe { get; set; }

    public virtual ProizvodniNalog ProizvodniNalog { get; set; }
  }
}
