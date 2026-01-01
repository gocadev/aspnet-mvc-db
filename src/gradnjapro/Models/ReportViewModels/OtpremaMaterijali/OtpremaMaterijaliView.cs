

using System.Collections.Generic;

namespace gradnjapro.Models.ReportViewModels.OtpremaMaterijali
{
  public class OtpremaMaterijaliView
  {
    public virtual ICollection<gradnjapro.Models.ReportViewModels.OtpremaMaterijali.OtpremaMaterijali> OtpremaMaterijali { get; set; }

    public virtual ICollection<gradnjapro.Models.ReportViewModels.OtpremaMaterijali.OtpremaMaterijaliZbirno> OtpremaMaterijaliZbirno { get; set; }
  }
}
