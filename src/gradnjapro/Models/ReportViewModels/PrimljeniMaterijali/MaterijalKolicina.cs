// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ReportViewModels.PrimljenjiMaterijali.MaterijalKolicina
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ReportViewModels.PrimljenjiMaterijali
{
  public class MaterijalKolicina
  {
    public int MaterijalId { get; set; }

    [Display(Name = "Materijal")]
    public string MaterijalNaziv { get; set; }

    [Display(Name = "Količina")]
    [DisplayFormat(DataFormatString = "{0:N2}")]
    public double Kolicina { get; set; }

    [Display(Name = "Jed. mere")]
    public string JedMere { get; set; }
  }
}
