// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ReportViewModels.OtpremaKupcima.OtpremaKolicinaPrevoznik
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ReportViewModels.OtpremaKupcima
{
  public class OtpremaKolicinaPrevoznik
  {
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Datum isporuke")]
    public DateTime DateDoc { get; set; }

    public int? ObjekatId { get; set; }

    public int? PrevoznikId { get; set; }

    public int? VozacId { get; set; }

    [Display(Name = "Prevoznik")]
    public string PrevoznikNaziv { get; set; }

    [Display(Name = "Vozač")]
    public string VozacNaziv { get; set; }

    public int MaterijalId { get; set; }

    [Display(Name = "Proizvod/Materijal")]
    public string MaterijalNaziv { get; set; }

    [Display(Name = "Količina")]
    [DisplayFormat(DataFormatString = "{0:N2}")]
    public double Kolicina { get; set; }

    [Display(Name = "Jed. mere")]
    public string JedMere { get; set; }
  }
}
