// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.AccountViewModels.UserRolesViewModel
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.AccountViewModels
{
  public class UserRolesViewModel
  {
    public string UserId { get; set; }

    [Display(Name = "Korisničko ime")]
    public string UserName { get; set; }

    public IEnumerable<RoleViewModel> RolesViewModel { get; set; }
  }
}
