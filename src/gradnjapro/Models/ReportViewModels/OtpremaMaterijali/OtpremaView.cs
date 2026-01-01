using System;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ReportViewModels.OtpremaMaterijali
{
  public class OtpremaView
  {
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Datum otpreme")]
    public DateTime DatumOtpreme { get; set; }

    public int PartnerId { get; set; }

    [Display(Name = "Kupac/Prevoznik")]
    public string PartnerNaziv { get; set; }

    public int? VozacId { get; set; }

    [Display(Name = "Vozač")]
    public string VozacNaziv { get; set; }
  }
}
