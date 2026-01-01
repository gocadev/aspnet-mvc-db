// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ProizvodniNalogViewModels.ProizvodniNalogView
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ProizvodniNalogViewModels
{
  public class ProizvodniNalogView
  {
    [Display(Name = "Broj")]
    public int Id { get; set; }

    public int VrstaDokumentaId { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Datum naloga")]
    public DateTime DateDoc { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Datum kreiranja")]
    public DateTime DateCreated { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Datum izmene")]
    public DateTime DateUpdated { get; set; }

    [Display(Name = "Opis naloga")]
    [MaxLength(100)]
    public string Opis { get; set; }

    [Display(Name = "Korisnik")]
    [MaxLength(128)]
    public string UserId { get; set; }

    public StatusDokumenta Status { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [Display(Name = "Skladište materijala")]
    public int ObjekatMaterijalId { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [Display(Name = "Skladište proizvoda")]
    public int ObjekatProizvodId { get; set; }

    [Display(Name = "Naručilac")]
    public int? PartnerId { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [Display(Name = "Proizvod")]
    public int ProizvodId { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:F2}")]
    [Display(Name = "Količina")]
    public double Kolicina { get; set; }

    [Display(Name = "Jed.mere")]
    [MaxLength(10)]
    public string JedMere { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:N2}")]
    [Display(Name = "Trošak")]
    public double Cena { get; set; }

    [DisplayFormat(DataFormatString = "{0:N2}")]
    [Display(Name = "Ukupni trošak")]
    public double Vrednost { get; set; }

    [Display(Name = "Kreiranje dokumenata")]
    public bool CreateDoc { get; set; }

    [Display(Name = "Receptura")]
    public int? RecepturaId { get; set; }

    [Display(Name = "Dokument naručioca")]
    public int? VrstaVezniDokumentId { get; set; }

    [Display(Name = "Broj unetog dokumenta naručioca")]
    public int? VezniDokumentId { get; set; }

    [Display(Name = "Broj dokumenta")]
    public string BrojVeznogDokumenta { get; set; }

    public virtual VrstaDokumenta VrstaDokumenta { get; set; }

    public virtual Receptura Receptura { get; set; }

    public virtual Objekat ObjekatMaterijal { set; get; }

    public virtual Objekat ObjekatProizvod { set; get; }

    public virtual Partner Partner { set; get; }

    public virtual Zalihe Zalihe { get; set; }

    public virtual ApplicationUser ApplicationUser { set; get; }

    public virtual ICollection<ProizvodniNalogStavka> ProizvodniNalogStavke { get; set; }
  }
}
