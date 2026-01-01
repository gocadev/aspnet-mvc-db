// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ObjekatViewModels.ObjekatView
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

namespace gradnjapro.Models.ObjekatViewModels
{
  public class ObjekatView
  {
    public int? Id { get; set; }

    public string Naziv { get; set; }

    public TipObjekta Tip { get; set; }

    public TipCene VrstaCene { get; set; }

    public virtual Objekat Objekat { get; set; }

    public virtual Zalihe Zalihe { get; set; }

    public virtual VrstaZaliha VrstaZaliha { get; set; }
  }
}
