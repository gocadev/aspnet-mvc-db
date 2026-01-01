// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.Popis
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gradnjapro.Models
{
  public class Popis
  {
    public int Id { get; set; }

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
    public int ObjekatId { get; set; }

    [ForeignKey("ObjekatId")]
    public virtual Objekat Objekat { set; get; }

    [ForeignKey("UserId")]
    public virtual ApplicationUser ApplicationUser { set; get; }

    public virtual ICollection<gradnjapro.Models.PopisStavke> PopisStavke { get; set; }
  }
}
