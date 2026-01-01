// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ProizvodniNalog
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gradnjapro.Models
{
  public class ProizvodniNalog
  {
    public ProizvodniNalog() => this.ProizvodniNalogStavke = (ICollection<ProizvodniNalogStavka>) new HashSet<ProizvodniNalogStavka>();

    [Key]
    [Display(Name = "Broj")]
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

    [Display(Name = "Opis naloga")]
    [MaxLength(100)]
    public string Opis { get; set; }

    [Display(Name = "Korisnik")]
    [MaxLength(128)]
    public string UserId { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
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
    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:N2}")]
    [Display(Name = "Količina")]
    public double Kolicina { get; set; }

    [Display(Name = "Jed.mere")]
    [MaxLength(10)]
    public string JedMere { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:N2}")]
    [Display(Name = "Trošak")]
    public double Cena { get; set; }

    [Display(Name = "Receptura")]
    public int? RecepturaId { get; set; }

    [Display(Name = "Kreiranje dokumenata")]
    public bool CreateDoc { get; set; }

    [Display(Name = "Dokument naručioca")]
    public int? VrstaVezniDokumentId { get; set; }

    [Display(Name = "Broj unetog dokumenta naručioca")]
    public int? VezniDokumentId { get; set; }

    [Display(Name = "Broj dokumenta")]
    public string BrojVeznogDokumenta { get; set; }

    [ForeignKey("VrstaDokumentaId")]
    public virtual VrstaDokumenta VrstaDokumenta { get; set; }

    [ForeignKey("RecepturaId")]
    public virtual Receptura Receptura { set; get; }

    [ForeignKey("ObjekatMaterijalId")]
    public virtual Objekat ObjekatMaterijal { set; get; }

    [ForeignKey("ObjekatProizvodId")]
    [NotMapped]
    public virtual Objekat ObjekatProizvod { set; get; }

    [ForeignKey("PartnerId")]
    public virtual Partner Partner { set; get; }

    [ForeignKey("ProizvodId")]
    public virtual Zalihe Zalihe { get; set; }

    [ForeignKey("UserId")]
    public virtual ApplicationUser ApplicationUser { set; get; }

    public virtual ICollection<ProizvodniNalogStavka> ProizvodniNalogStavke { get; set; }
  }
}
