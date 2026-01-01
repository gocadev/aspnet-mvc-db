// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.Receptura
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gradnjapro.Models
{
  public class Receptura
  {
    public Receptura() => this.RecepturaStavke = (ICollection<RecepturaStavka>) new HashSet<RecepturaStavka>();

    public int Id { get; set; }

    public int ProizvodId { get; set; }

    [Display(Name = "Opis dokumenta")]
    [MaxLength(100)]
    public string Opis { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Datum recepture")]
    public DateTime DateDoc { get; set; }

    public StatusDokumenta Status { get; set; }

    [Display(Name = "Korisnik")]
    [MaxLength(128)]
    public string UserId { get; set; }

    [ForeignKey("ProizvodId")]
    public virtual Zalihe Zalihe { get; set; }

    [Required]
    [ForeignKey("UserId")]
    public virtual ApplicationUser ApplicationUser { set; get; }

    public virtual ICollection<RecepturaStavka> RecepturaStavke { get; set; }

    public virtual ICollection<gradnjapro.Models.ProizvodniNalog> ProizvodniNalog { get; set; }
  }
}
