// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.RecepturaViewModels.RecepturaStavkeViewModel
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.Collections.Generic;

namespace gradnjapro.Models.RecepturaViewModels
{
  public class RecepturaStavkeViewModel
  {
    public virtual RecepturaView RecepturaView { get; set; }

    public virtual IList<RecepturaStavkaView> ReceptureStavkaView { get; set; }
  }
}
