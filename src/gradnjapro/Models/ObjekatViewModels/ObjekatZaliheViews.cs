// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ObjekatViewModels.ObjekatZaliheViews
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.Collections.Generic;

namespace gradnjapro.Models.ObjekatViewModels
{
  public class ObjekatZaliheViews
  {
    public virtual ObjekatView ObjekatView { get; set; }

    public virtual IList<gradnjapro.Models.ObjekatViewModels.ZaliheView> ZaliheView { get; set; }
  }
}
