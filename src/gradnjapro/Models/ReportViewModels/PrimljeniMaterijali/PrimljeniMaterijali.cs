// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ReportViewModels.PrimljenjiMaterijali.PrimljeniMaterijali
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace gradnjapro.Models.ReportViewModels.PrimljenjiMaterijali
{
  public class PrimljeniMaterijali
  {
    [NotMapped]
    public virtual ICollection<gradnjapro.Models.ReportViewModels.PrimljeniMaterijali.MaterijaliParametri> MaterijaliParametri { get; set; }

    public ICollection<MaterijalKolicina> MaterijaliKolicina { get; set; }
  }
}
