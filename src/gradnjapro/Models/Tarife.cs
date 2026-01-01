// Decompiled with JetBrains decompiler
// Type: gradnjapro.Models.Tarife
// Assembly: gradnjapro, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 106E974C-0B46-4261-A895-3ABDB05E3618
// Assembly location: D:\gradnjapro.com\gradnjapro.dll

using System;
using System.ComponentModel.DataAnnotations;

namespace gradnjapro.Models
{
  public class Tarife
  {
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Naziv { get; set; }

    public Tarifa Tip { get; set; }

    public double Stopa { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, DataFormatString = "{0:dd/MM/yyyy}")]
    [Display(Name = "Datum važenja")]
    public DateTime DateCreated { get; set; }
  }
}
