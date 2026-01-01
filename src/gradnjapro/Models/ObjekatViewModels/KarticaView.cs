// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ObjekatViewModels.KarticaView
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ObjekatViewModels
{
  public class KarticaView
  {
    public virtual ZaliheDokView ZaliheDokView { get; set; }

    public virtual ICollection<ZaliheStavkaView> ZaliheStavkeView { get; set; }

    [DisplayFormat(DataFormatString = "{0:N2}")]
    public double Ukupno { get; set; }
  }
}
