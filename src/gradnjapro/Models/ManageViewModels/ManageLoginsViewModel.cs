// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ManageViewModels.ManageLoginsViewModel
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace gradnjapro.Models.ManageViewModels
{
  public class ManageLoginsViewModel
  {
    public IList<UserLoginInfo> CurrentLogins { get; set; }

    public IList<UserLoginInfo> OtherLogins { get; set; }
  }
}
