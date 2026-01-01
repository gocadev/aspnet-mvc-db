// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.RecepturaStavka
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gradnjapro.Models
{
  public class RecepturaStavka
  {
    [Key]
    public int Id { get; set; }

    public int Stavka { get; set; }

    public int RecepturaId { get; set; }

    public int MaterijalId { get; set; }

    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:F2}")]
    public double Kolicina { get; set; }

    public string JedMere { get; set; }

    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:F2}")]
    public double Skart { get; set; }

    [ForeignKey("MaterijalId")]
    public virtual Zalihe Zalihe { get; set; }

    [ForeignKey("RecepturaId")]
    public virtual Receptura Receptura { get; set; }
  }
}
