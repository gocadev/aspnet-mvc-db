// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ReportViewModels.KolicinaZaliha
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ReportViewModels
{
  public class KolicinaZaliha
  {
    public int? IdObjekta { get; set; }

    public int IdDokumenta { get; set; }

    public string Skracenica { get; set; }

    public int? IdVrstaZaliha { get; set; }

    public int IdZalihe { get; set; }

    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:N2}")]
    [Display(Name = "Jedinica mere")]
    public string JedMere { get; set; }

    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:N2}")]
    [Display(Name = "Količina")]
    public double Kolicina { get; set; }

    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:N2}")]
    [Display(Name = "Ukupna količina")]
    public double UkupnaKolicina { get; set; }
  }
}
