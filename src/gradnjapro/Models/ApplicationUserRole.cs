// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.ApplicationUserRole
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using Microsoft.AspNetCore.Identity;

namespace gradnjapro.Models
{
  public class ApplicationUserRole : IdentityUserRole<string>
  {
    public virtual ApplicationUser User { get; set; }

    public virtual ApplicationRole Role { get; set; }
  }
}
