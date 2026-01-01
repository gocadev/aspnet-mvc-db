// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ObjekatZalihe
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gradnjapro.Models
{
  public class ObjekatZalihe
  {
    public int Id { get; set; }

    [Display(Name = "Objekat skladištenja")]
    public int? ObjekatId { get; set; }

    [Display(Name = "Zalihe")]
    public int ZaliheId { get; set; }

    [Display(Name = "Kolicina")]
    [DisplayFormat(DataFormatString = "{0:N2}")]
    public double Kolicina { get; set; }

    [Display(Name = "Cena")]
    [DisplayFormat(DataFormatString = "{0:N2}")]
    public double Cena { get; set; }

    [ForeignKey("ObjekatId")]
    public virtual Objekat Objekat { get; set; }

    [ForeignKey("ZaliheId")]
    public virtual Zalihe Zalihe { get; set; }
  }
}
