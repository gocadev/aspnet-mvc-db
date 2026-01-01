// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.Vozac
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models
{
  public class Vozac
  {
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [MaxLength(30)]
    public string Ime { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [MaxLength(30)]
    public string Prezime { get; set; }

    public virtual ICollection<Dokument> DokumentVozac { get; set; }
  }
}
