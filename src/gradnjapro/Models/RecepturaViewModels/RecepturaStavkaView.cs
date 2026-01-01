// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.RecepturaViewModels.RecepturaStavkaView
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.RecepturaViewModels
{
  public class RecepturaStavkaView
  {
    [Key]
    public int Id { get; set; }

    public int Stavka { get; set; }

    public int RecepturaId { get; set; }

    public int MaterijalId { get; set; }

    public string Naziv { get; set; }

    public string JedMere { get; set; }

    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:F2}")]
    public double Kolicina { get; set; }

    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:F2}")]
    public double Skart { get; set; }

    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:F2}")]
    public double IznosSkarta { get; set; }

    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:F2}")]
    public double NominalnaKolicina { get; set; }

    public virtual Zalihe Zalihe { get; set; }

    public virtual Receptura Receptura { get; set; }
  }
}
