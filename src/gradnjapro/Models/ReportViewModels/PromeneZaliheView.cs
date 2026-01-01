// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ReportViewModels.PromeneZaliheView
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models.ReportViewModels
{
  public class PromeneZaliheView
  {
    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Od datuma")]
    public DateTime OdDatuma { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Do datuma")]
    public DateTime DoDatuma { get; set; }

    [Display(Name = "Skladište")]
    public int ObjekatId { get; set; }

    [Display(Name = "Skladište")]
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string ObjekatNaziv { get; set; }

    [Display(Name = "Dokument")]
    public int DokumentId { get; set; }

    [Display(Name = "Vrsta dokumenta")]
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string DokumentNaziv { get; set; }

    [Display(Name = "Zalihe")]
    public int ZaliheId { get; set; }

    [Display(Name = "Zalihe")]
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string ZaliheNaziv { get; set; }

    [Display(Name = "Vrsta zaliha")]
    public int VrstaZalihaId { get; set; }

    [Display(Name = "Vrsta zaliha")]
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string VrstaZalihaNaziv { get; set; }

    public virtual IList<KolicinaZalihaView> KolicinaMaterijalaView { get; set; }
  }
}
