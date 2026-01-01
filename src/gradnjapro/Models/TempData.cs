// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.TempData
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models
{
  public class TempData
  {
    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Datum naloga")]
    public DateTime DateDoc { get; set; }

    [MaxLength(128)]
    public string Proizvod { get; set; }

    [Display(Name = "Količina prooizvoda")]
    public double? KolicinaProizvoda { get; set; }

    public double? C1 { get; set; }

    public double? C2 { get; set; }

    public double? C3 { get; set; }

    public double? C4 { get; set; }

    public double? C5 { get; set; }

    public double? C6 { get; set; }

    public double? C7 { get; set; }

    public double? C8 { get; set; }

    public double? C9 { get; set; }

    public double? C10 { get; set; }

    public double? C11 { get; set; }

    public double? C12 { get; set; }
  }
}
