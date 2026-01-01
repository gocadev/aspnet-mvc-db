// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.DokumentViewModels.DokumentStanjeView
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.DokumentViewModels
{
  public class DokumentStanjeView
  {
    public int Id { get; set; }

    [Display(Name = "Broj dokumenta")]
    public string Broj { get; set; }

    [Display(Name = "Vrsta dokumenta")]
    [DefaultValue(1)]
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

    [Display(Name = "Broj dokumenta")]
    public int? VezniDokumentId { get; set; }

    [Display(Name = "Opis dokumenta")]
    public string Opis { get; set; }

    [Display(Name = "Korisnik")]
    public string UserId { get; set; }

    public StatusDokumenta Status { get; set; }

    [Display(Name = "Objekat skladištenja")]
    public int? ObjekatId { get; set; }

    public virtual VrstaDokumenta VrstaDokumenta { get; set; }

    public virtual Objekat Objekat { set; get; }

    public virtual ApplicationUser ApplicationUser { set; get; }
  }
}
