// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ReportViewModels.UsersLoginsView
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ReportViewModels
{
  public class UsersLoginsView
  {
    public string Id { get; set; }

    public string UserName { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Od datuma")]
    public DateTime OdDatuma { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Do datuma")]
    public DateTime DoDatuma { get; set; }

    public LoginStatus Status { get; set; }
  }
}
