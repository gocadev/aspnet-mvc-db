// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.RecepturaViewModels.RecepturaView
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.RecepturaViewModels
{
  public class RecepturaView
  {
    [Display(Name = "Broj")]
    public int Id { get; set; }

    [Display(Name = "Proizvod")]
    public int ProizvodId { get; set; }

    [Display(Name = "Naziv")]
    public string Naziv { get; set; }

    [Display(Name = "Opis dokumenta")]
    [MaxLength(100)]
    public string Opis { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Datum recepture")]
    public DateTime DateDoc { get; set; }

    public StatusDokumenta Status { get; set; }

    [Display(Name = "Korisnik")]
    public string UserId { get; set; }

    public virtual ApplicationUser ApplicationUser { set; get; }

    public virtual Zalihe Zalihe { get; set; }
  }
}
