// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ManageViewModels.ChangePasswordViewModel
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ManageViewModels
{
  public class ChangePasswordViewModel
  {
    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Trenutna lozinka")]
    public string OldPassword { get; set; }

    [Required]
    [StringLength(100, ErrorMessage = "{0} mora imati najmanje {2} i najviše {1} karaktera.", MinimumLength = 6)]
    [DataType(DataType.Password)]
    [Display(Name = "Nova lozinka")]
    public string NewPassword { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Potvrdi novu lozinku")]
    [Compare("NewPassword", ErrorMessage = "Unete lozinke nisu iste.")]
    public string ConfirmPassword { get; set; }
  }
}
