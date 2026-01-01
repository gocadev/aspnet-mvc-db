// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ObjekatViewModels.ZaliheView
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ObjekatViewModels
{
  public class ZaliheView
  {
    public int Id { get; set; }

    public int ObjekatId { get; set; }

    [Display(Name = "Zalihe")]
    public int ZaliheId { get; set; }

    [Display(Name = "Naziv")]
    public string Naziv { get; set; }

    [Display(Name = "Marka")]
    public string Marka { get; set; }

    [Display(Name = "Količina")]
    [DisplayFormat(DataFormatString = "{0:N2}")]
    public double Kolicina { get; set; }

    [Display(Name = "Cena")]
    [DisplayFormat(DataFormatString = "{0:N2}")]
    public double Cena { get; set; }

    [Display(Name = "Jedinica mere")]
    public string JedMere { get; set; }

    [DisplayFormat(DataFormatString = "{0:N2}")]
    public double Vrednost { get; set; }

    [Display(Name = "Vrsta zaliha")]
    public string VrstaZalihaNaziv { get; set; }

    [Display(Name = "Tip zaliha")]
    public virtual Zalihe Zalihe { get; set; }
  }
}
