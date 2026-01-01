// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.DokumentStavka
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gradnjapro.Models
{
  public class DokumentStavka
  {
    [Key]
    public int Id { get; set; }

    public int? DokumentId { get; set; }

    [Display(Name = "Redni broj")]
    public int? Stavka { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    public int ZaliheId { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [DisplayFormat(DataFormatString = "{0:N2}")]
    public double Kolicina { get; set; }

    [MaxLength(20)]
    public string JedMere { get; set; }

    [DisplayFormat(DataFormatString = "{0:N2}")]
    public double Cena { get; set; }

    [ForeignKey("ZaliheId")]
    public virtual Zalihe Zalihe { get; set; }

    [ForeignKey("DokumentId")]
    public virtual Dokument Dokument { get; set; }
  }
}
