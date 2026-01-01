// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.AccountViewModels.RegisterViewModel
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.AccountViewModels
{
  public class RegisterViewModel
  {
    public string Id { get; set; }

    [Required]
    [Display(Name = "Korisničko ime")]
    public string UserName { get; set; }

    [Required]
    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; }

    [Required]
    [Display(Name = "Ime")]
    public string FirstName { get; set; }

    [Required]
    [Display(Name = "Prezime")]
    public string LastName { get; set; }

    [Required]
    [StringLength(100, ErrorMessage = "{0} mora imati {2} i dužine {1}.", MinimumLength = 6)]
    [DataType(DataType.Password)]
    [Display(Name = "Lozinka")]
    public string Password { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Potvrda lozinke")]
    [Compare("Password", ErrorMessage = "Potvrda lozinke se ne poklapa sa prethodno unetom.")]
    public string ConfirmPassword { get; set; }
  }
}
