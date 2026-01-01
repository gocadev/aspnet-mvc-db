// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ReportViewModels.PrimljenjiMaterijali.PrimljeniMaterijaliObjekat
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ReportViewModels.PrimljenjiMaterijali
{
  public class PrimljeniMaterijaliObjekat
  {
    [Display(Name = "Objekat")]
    public int ObjekatId { get; set; }

    [Display(Name = "Vozac")]
    public int? VozacId { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Od datuma")]
    public DateTime OdDatuma { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Do datuma")]
    public DateTime DoDatuma { get; set; }
  }
}
