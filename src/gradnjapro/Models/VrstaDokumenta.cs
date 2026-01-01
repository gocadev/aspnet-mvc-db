// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.VrstaDokumenta
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gradnjapro.Models
{
  public class VrstaDokumenta
  {
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Naziv { get; set; }

    [Required]
    [MaxLength(10)]
    [Display(Name = "Skraćenica")]
    public string Skracenica { get; set; }

    public PromenaStanja Stanje { get; set; }

    public PromenaCene Cena { get; set; }

    public virtual ICollection<gradnjapro.Models.Dokument> Dokument { get; set; }

    [InverseProperty("VrstaVezniDokument")]
    public virtual ICollection<gradnjapro.Models.Dokument> VezniDokument { get; set; }

    public virtual ICollection<gradnjapro.Models.ProizvodniNalog> ProizvodniNalog { get; set; }
  }
}
