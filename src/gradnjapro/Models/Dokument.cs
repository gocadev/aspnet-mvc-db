// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.Dokument
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gradnjapro.Models
{
  public class Dokument
  {
    public Dokument() => this.DokumentStavka = (ICollection<gradnjapro.Models.DokumentStavka>) new HashSet<gradnjapro.Models.DokumentStavka>();

    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [Display(Name = "Vrsta dokumenta")]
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

    [Display(Name = "Opis dokumenta")]
    [MaxLength(100)]
    public string Opis { get; set; }

    [Display(Name = "Korisnik")]
    [MaxLength(128)]
    public string UserId { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    public StatusDokumenta Status { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [Display(Name = "Objekat skladištenja")]
    public int? ObjekatId { get; set; }

    [Display(Name = "Kupac/ Dobavljač/ Proizvođač/ Gradilište")]
    public int? PartnerId { get; set; }

    [Display(Name = "Prevoz")]
    public int? PrevoznikId { get; set; }

    [Display(Name = "Otpremnica dobavljača ili drugi dokument")]
    public int? VrstaVezniDokumentId { get; set; }

    [Display(Name = "Broj otpremnice dobavljača ili drugog dokumenta")]
    public string BrojVeznogDokumenta { get; set; }

    public int? VezniDokumentId { get; set; }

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
    public string Broj { get; set; }

    [Display(Name = "Vozač")]
    public int? VozacId { get; set; }

    [Display(Name = "Reg. broj vozila")]
    public int? VoziloId { get; set; }

    [Display(Name = "Generisananje dokumenata")]
    public bool GenDoc { get; set; }

    [ForeignKey("VrstaDokumentaId")]
    public virtual VrstaDokumenta VrstaDokumenta { get; set; }

    [ForeignKey("VrstaVezniDokumentId")]
    [NotMapped]
    public virtual VrstaDokumenta VrstaVezniDokument { get; set; }

    [ForeignKey("ObjekatId")]
    public virtual Objekat Objekat { set; get; }

    [ForeignKey("PartnerId")]
    public virtual Partner Partner { set; get; }

    [ForeignKey("PrevoznikId")]
    [NotMapped]
    public virtual Partner Prevoznik { set; get; }

    [ForeignKey("UserId")]
    public virtual ApplicationUser ApplicationUser { set; get; }

    public virtual ICollection<gradnjapro.Models.DokumentStavka> DokumentStavka { get; set; }

    public virtual Vozilo Vozila { get; set; }

    public virtual Vozac Vozaci { get; set; }
  }
}
