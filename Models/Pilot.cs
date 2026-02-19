using System.ComponentModel.DataAnnotations;

namespace PortSpatialProiect.Models;

public class Pilot
{
    public int PilotId { get; set; }
    [Required, StringLength(80), Display(Name = "Nume Pilot")]
    public string NumeComplet { get; set; } = string.Empty;
    [Required, StringLength(30)]
    public string Grad { get; set; } = string.Empty;
    [Required, Range(0, 50)]
    public int AniExperienta { get; set; }
    public ICollection<Misiune> Misiuni { get; set; } = new List<Misiune>();
}