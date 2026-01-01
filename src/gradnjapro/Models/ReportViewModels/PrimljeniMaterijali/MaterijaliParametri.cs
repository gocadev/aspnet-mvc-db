// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ReportViewModels.PrimljeniMaterijali.MaterijaliParametri
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ReportViewModels.PrimljeniMaterijali
{
  public class MaterijaliParametri
  {
    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Datum")]
    public DateTime DateDoc { get; set; }

    public int? PartnerId { get; set; }

    public int? VrstaDokumentaId { get; set; }

    [Display(Name = "Dobavljač/Gradilište/Skladište")]
    public string PartnerNaziv { get; set; }

    public int? PrevoznikId { get; set; }

    [Display(Name = "Prevoznik")]
    public string PrevoznikNaziv { get; set; }

    [Display(Name = "Materijal/Proizvod")]
    public int MaterijalId { get; set; }

    [Display(Name = "Materijal/Proizvod")]
    public string MaterijalNaziv { get; set; }

    [Display(Name = "Količina")]
    [DisplayFormat(DataFormatString = "{0:N2}")]
    public double Kolicina { get; set; }

    [Display(Name = "Jed. mere")]
    public string JedMere { get; set; }
  }
}
