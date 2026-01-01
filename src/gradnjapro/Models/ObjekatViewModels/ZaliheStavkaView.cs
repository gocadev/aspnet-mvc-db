// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ObjekatViewModels.ZaliheStavkaView
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ObjekatViewModels
{
  public class ZaliheStavkaView
  {
    public int ZaliheId { get; set; }

    public string VrstaDok { get; set; }

    public string BrojDok { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Datum dokumenta")]
    public DateTime DateDoc { get; set; }

    [Display(Name = "Količina")]
    [DisplayFormat(DataFormatString = "{0:N2}")]
    public double Kolicina { get; set; }

    [Display(Name = "Cena")]
    [DisplayFormat(DataFormatString = "{0:N2}")]
    public double Cena { get; set; }

    [Display(Name = "Jedinica mere")]
    public string JedMere { get; set; }

    [DisplayFormat(DataFormatString = "{0:N2}")]
    public double Vrednost { get; set; }

    public virtual Zalihe Zalihe { get; set; }

    public virtual DokumentStavka DokumentStavka { get; set; }

    public virtual VrstaDokumenta VrstaDokumenta { get; set; }
  }
}
