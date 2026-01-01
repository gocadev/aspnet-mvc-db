// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.DokumentViewModels.DokumentStanjeViewModel
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.Collections.Generic;

namespace gradnjapro.Models.DokumentViewModels
{
  public class DokumentStanjeViewModel
  {
    public DokumentStanjeView DokumentStanje { get; set; }

    public IList<gradnjapro.Models.DokumentViewModels.DokumentStavkeView> DokumentStavkeView { get; set; }
  }
}
