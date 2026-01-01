// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.VrstaZaliha
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models
{
  public class VrstaZaliha
  {
    public int Id { get; set; }

    [Required(ErrorMessage = "Obevazan unos.")]
    [MaxLength(50)]
    public string Naziv { get; set; }

    [MaxLength(100)]
    public string Opis { get; set; }

    public virtual ICollection<gradnjapro.Models.Zalihe> Zalihe { get; set; }
  }
}
