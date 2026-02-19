using System.ComponentModel.DataAnnotations;

namespace PortSpatialProiect.Models;

public class Nava
{
    public int NavaId { get; set; }
    [Required, StringLength(100), Display(Name = "Nume Navă")]
    public string Nume { get; set; } = string.Empty;
    [Required, StringLength(50)]
    public string TipNava { get; set; } = string.Empty;
    public int DocId { get; set; }
    public Doc? Doc { get; set; }
    public ICollection<Misiune> Misiuni { get; set; } = new List<Misiune>();
}