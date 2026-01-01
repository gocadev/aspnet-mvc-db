// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.AccountViewModels.LoginViewModel
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.AccountViewModels
{
  public class LoginViewModel
  {
    [Required]
    [Display(Name = "Korisničko ime")]
    public string UserName { get; set; }

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Lozinka")]
    public string Password { get; set; }

    [Display(Name = "Zapamti me?")]
    public bool RememberMe { get; set; }
  }
}
