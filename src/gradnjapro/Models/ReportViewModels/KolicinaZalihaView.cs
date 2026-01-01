// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ReportViewModels.KolicinaZalihaView
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ReportViewModels
{
  public class KolicinaZalihaView
  {
    public int? IdObjekta { get; set; }

    [Display(Name = "Objekat skladištenja")]
    public string Objekat { get; set; }

    [Display(Name = "Skraćenica dokumenta")]
    public string Skracenica { get; set; }

    [Display(Name = "Dokument")]
    public string Dokument { get; set; }

    [Display(Name = "Vrsta Zaliha")]
    public int? IdVrstaZaliha { get; set; }

    public string VrstaZaliha { get; set; }

    [Display(Name = "Zalihe")]
    public int IdZalihe { get; set; }

    public string Zalihe { get; set; }

    [Display(Name = "Jedinica mere")]
    public string JedMere { get; set; }

    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:F2}")]
    [Display(Name = "Količina")]
    public double Kolicina { get; set; }

    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:N2}")]
    [Display(Name = "Ukupna količina")]
    public double UkupnaKolicina { get; set; }
  }
}
