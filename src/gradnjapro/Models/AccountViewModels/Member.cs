// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.Member
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models
{
  public class Member
  {
    [Display(Name = "Ime")]
    public string FirstName { get; set; }

    [Display(Name = "Prezime")]
    public string LastName { get; set; }

    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; }

    [Display(Name = "Adresa")]
    public string Address { get; set; }

    [Display(Name = "Grad")]
    public string City { get; set; }

    [Display(Name = "Država")]
    public string State { get; set; }

    [Display(Name = "Ptt Broj")]
    public string Zip { get; set; }

    [Display(Name = "Status korisnika")]
    public MemberStatus Status { get; set; }
  }
}
