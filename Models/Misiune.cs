using System.ComponentModel.DataAnnotations;

namespace PortSpatialProiect.Models;

public class Misiune
{
    public int MisiuneId { get; set; }
    [Required, StringLength(100), Display(Name = "Destinație")]
    public string Destinatie { get; set; } = string.Empty;
    [Required, DataType(DataType.Date)]
    public DateTime DataLansare { get; set; }
    public int NavaId { get; set; }
    public Nava? Nava { get; set; }
    public int PilotId { get; set; }
    public Pilot? Pilot { get; set; }
    public ICollection<Pasager> Pasageri { get; set; } = new List<Pasager>();
}