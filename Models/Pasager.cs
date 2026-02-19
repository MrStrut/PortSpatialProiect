using System.ComponentModel.DataAnnotations;

namespace PortSpatialProiect.Models;

public class Pasager
{
    public int PasagerId { get; set; }
    [Required, StringLength(100)]
    public string Nume { get; set; } = string.Empty;
    [Required, StringLength(20), Display(Name = "ID Galactic")]
    public string IdentificareGalactica { get; set; } = string.Empty;
    public bool AsistentaMedicala { get; set; }
    public int MisiuneId { get; set; }
    public Misiune? Misiune { get; set; }
}