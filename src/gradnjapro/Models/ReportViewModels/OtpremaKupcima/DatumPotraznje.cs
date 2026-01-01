// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ReportViewModels.OtpremaKupcima.DatumPotraznje
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ReportViewModels.OtpremaKupcima
{
  public class DatumPotraznje
  {
    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Datum")]
    public DateTime DateDoc { get; set; }
  }
}
