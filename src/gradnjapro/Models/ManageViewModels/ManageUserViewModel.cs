// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ManageViewModels.ManageUserViewModel
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ManageViewModels
{
  public class ManageUserViewModel
  {
    public string Id { get; set; }

    [Display(Name = "Ime")]
    public string FirstName { get; set; }

    [Display(Name = "Prezime")]
    public string LastName { get; set; }

    [Display(Name = "Email")]
    public string Email { get; set; }

    public bool LockoutEnabled { get; set; }

    public DateTimeOffset? LockoutEnd { get; set; }

    [Display(Name = "Korisničko ime")]
    public string UserName { get; set; }

    [Display(Name = "Lozinka")]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Display(Name = "Status")]
    public MemberStatus Status { get; set; }
  }
}
