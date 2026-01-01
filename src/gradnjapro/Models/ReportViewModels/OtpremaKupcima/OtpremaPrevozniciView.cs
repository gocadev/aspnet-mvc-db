// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ReportViewModels.OtpremaKupcima.OtpremaPrevozniciView
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.Collections.Generic;

namespace gradnjapro.Models.ReportViewModels.OtpremaKupcima
{
  public class OtpremaPrevozniciView
  {
    public virtual ICollection<gradnjapro.Models.ReportViewModels.OtpremaMaterijali.OtpremaView> Otprema { get; set; }

    public virtual ICollection<gradnjapro.Models.ReportViewModels.OtpremaKupcima.OtpremaKolicinaPrevoznik> OtpremaKolicinaPrevoznik { get; set; }

    public virtual ICollection<gradnjapro.Models.ReportViewModels.OtpremaKupcima.OtpremaZaliheKolicina> OtpremaZaliheKolicina { get; set; }
  }
}
