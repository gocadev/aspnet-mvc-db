// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ReportViewModels.PrijavaKorisnika.PrijavaKorisnikaView
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ReportViewModels.PrijavaKorisnika
{
  public class PrijavaKorisnikaView
  {
    [Display(Name = "Korisnik")]
    public string UserName { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true)]
    [Display(Name = "Datum prijave/odjave")]
    public DateTime DateLogin { get; set; }

    public LoginStatus Status { get; set; }

    public string Session { get; set; }
  }
}
