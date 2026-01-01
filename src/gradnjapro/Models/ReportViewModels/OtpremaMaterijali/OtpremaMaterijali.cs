// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ReportViewModels.OtpremaMaterijali.OtpremaMaterijali
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ReportViewModels.OtpremaMaterijali
{
  public class OtpremaMaterijali
  {
    [DataType(DataType.Date)]
    [DisplayFormat(ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Datum otpreme")]
    public DateTime DatumOtpreme { get; set; }

    public int? VrstaDokumentaId { get; set; }

    public int? PartnerId { get; set; }

    [Display(Name = "Kupac/Gradilište/Skladište")]
    public string PartnerNaziv { get; set; }

    public int MaterijalId { get; set; }

    [Display(Name = "Materijal/Proizvod")]
    [DisplayFormat(DataFormatString = "{0:N2}")]
    public string MaterijalNaziv { get; set; }

    [Display(Name = "Količina")]
    [DisplayFormat(DataFormatString = "{0:N2}")]
    public double Kolicina { get; set; }

    [Display(Name = "Jed. Mere")]
    public string JedMere { get; set; }
  }
}
