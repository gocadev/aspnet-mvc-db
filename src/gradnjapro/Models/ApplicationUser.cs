// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ApplicationUser
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gradnjapro.Models
{
  public class ApplicationUser : IdentityUser
  {
    [Required(ErrorMessage = "Obevazan unos.")]
    [Display(Name = "Ime")]
    [MaxLength(30)]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [Display(Name = "Prezime")]
    [MaxLength(50)]
    public string LastName { get; set; }

    [Display(Name = "Adresa")]
    [MaxLength(100)]
    public string Address { get; set; }

    [Display(Name = "Grad")]
    [MaxLength(50)]
    public string City { get; set; }

    [Display(Name = "Država")]
    [MaxLength(50)]
    public string State { get; set; }

    [Display(Name = "Ptt Broj")]
    [MaxLength(20)]
    public string Zip { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [Display(Name = "Status korisnika")]
    public MemberStatus Status { get; set; }

    [NotMapped]
    public virtual ICollection<gradnjapro.Models.Dokument> Validatori { get; set; }

    public virtual ICollection<gradnjapro.Models.Dokument> Dokument { get; set; }

    public virtual ICollection<gradnjapro.Models.ProizvodniNalog> ProizvodniNalog { get; set; }

    public virtual ICollection<gradnjapro.Models.Receptura> Receptura { get; set; }

    public virtual ICollection<ApplicationUserRole> UserRoles { get; set; }
  }
}
