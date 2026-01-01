using System.Collections.Generic;

namespace gradnjapro.Models.ReportViewModels.OtpremaKupcima
{
  public class OtpremaKupciView
  {
    public virtual ICollection<gradnjapro.Models.ReportViewModels.OtpremaMaterijali.OtpremaView> Otprema { get; set; }

    public virtual ICollection<gradnjapro.Models.ReportViewModels.OtpremaKupcima.DatumPotraznje> DatumPotraznje { get; set; }

    public virtual ICollection<gradnjapro.Models.ReportViewModels.OtpremaKupcima.PotraznjaKolicina> PotraznjaKolicina { get; set; }

    public virtual ICollection<gradnjapro.Models.ReportViewModels.OtpremaKupcima.OtpremaKolicinaSkladista> OtpremaKolicinaSkladista { get; set; }

    public virtual ICollection<gradnjapro.Models.ReportViewModels.OtpremaKupcima.OtpremaZaliheKolicina> OtpremaZaliheKolicina { get; set; }
  }
}
