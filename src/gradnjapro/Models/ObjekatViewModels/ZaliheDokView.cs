// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ObjekatViewModels.ZaliheDokView
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ObjekatViewModels
{
  public class ZaliheDokView
  {
    public int Id { get; set; }

    [Display(Name = "Zalihe")]
    public int ZaliheId { get; set; }

    [Display(Name = "Naziv")]
    public string Naziv { get; set; }

    [Display(Name = "Marka")]
    public string Marka { get; set; }

    public virtual Zalihe Zalihe { get; set; }
  }
}
