// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ManageViewModels.IndexViewModel
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ManageViewModels
{
  public class IndexViewModel
  {
    public bool HasPassword { get; set; }

    public IList<UserLoginInfo> Logins { get; set; }

    [Display(Name = "Broj telefona")]
    public string PhoneNumber { get; set; }

    public bool TwoFactor { get; set; }

    public bool BrowserRemembered { get; set; }
  }
}
