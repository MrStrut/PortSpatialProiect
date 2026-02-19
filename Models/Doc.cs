using System.ComponentModel.DataAnnotations;

namespace PortSpatialProiect.Models;

public class Doc
{
    public int DocId { get; set; }
    [Required, StringLength(50), Display(Name = "Sector Doc")]
    public string NumeSector { get; set; } = string.Empty;
    [Required, Range(1, 100)]
    public int CapacitateMaxima { get; set; }
    public ICollection<Nava> Nave { get; set; } = new List<Nava>();
}