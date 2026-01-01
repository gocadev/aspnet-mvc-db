// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.DokumentViewModels.DokumentView
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.DokumentViewModels
{
  public class DokumentView
  {
    public int Id { get; set; }

    [Display(Name = "Dokument")]
    public int VrstaDokumentaId { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Datum dokumenta")]
    public DateTime DateDoc { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Datum kreiranja")]
    public DateTime DateCreated { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Datum izmene")]
    public DateTime DateUpdated { get; set; }

    [Display(Name = "Otpremnica dobavljača ili drugi dokument")]
    public int? VrstaVezniDokumentId { get; set; }

    [DisplayFormat(ConvertEmptyStringToNull = true)]
    [Display(Name = "Broj otpremnice dobavljača ili drugog dokumenta")]
    public string BrojVeznogDokumenta { get; set; }

    public int? VezniDokumentId { get; set; }

    [Display(Name = "Opis dokumenta")]
    public string Opis { get; set; }

    [Display(Name = "Korisnik")]
    public string UserId { get; set; }

    public StatusDokumenta Status { get; set; }

    [Display(Name = "Objekat skladištenja")]
    public int? ObjekatId { get; set; }

    [Display(Name = "Kupac/ Dobavljač/ Proizvođač/ Gradilište")]
    public int? PartnerId { get; set; }

    [Display(Name = "Prevoznik")]
    public int? PrevoznikId { get; set; }

    [Display(Name = "Potvrda")]
    public StatusPotvrde Validacija { get; set; }

    [Display(Name = "Magacioner")]
    [DisplayFormat(ConvertEmptyStringToNull = true)]
    [MaxLength(128)]
    public string KorisnikId { get; set; }

    [Display(Name = "Napomena")]
    [MaxLength(128)]
    public string Napomena { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Datum potvrde")]
    public DateTime? DateValidated { get; set; }

    [Display(Name = "Broj dokumenta")]
    [MaxLength(30)]
    [Required(ErrorMessage = "Obevazan unos.")]
    public string Broj { get; set; }

    [Display(Name = "Vozač")]
    public int? VozacId { get; set; }

    public string VozacIme { get; set; }

    [Display(Name = "Reg. broj vozila")]
    public int? VoziloId { get; set; }

    public string RegBroj { get; set; }

    [Display(Name = "Generisanje dokumenata")]
    public bool GenDoc { get; set; }

    public virtual VrstaDokumenta VrstaVezniDokument { get; set; }

    public virtual VrstaDokumenta VrstaDokumenta { get; set; }

    public virtual Objekat Objekat { set; get; }

    public virtual Partner Partner { set; get; }

    public virtual Partner Prevoznik { set; get; }

    public virtual ApplicationUser ApplicationUser { set; get; }

    public virtual Vozilo Vozila { get; set; }

    public virtual Vozac Vozaci { get; set; }
  }
}
