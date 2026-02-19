using Microsoft.EntityFrameworkCore;
using PortSpatialProiect.Models;

namespace PortSpatialProiect.Data;

public class PortSpatialContext : DbContext
{
    public PortSpatialContext(DbContextOptions<PortSpatialContext> options)
        : base(options)
    {
    }

    // Acestea sunt cele 5 tabele cerute pentru sistemul informatic 
    public DbSet<Doc> Docuri { get; set; }
    public DbSet<Nava> Nave { get; set; }
    public DbSet<Pilot> Piloti { get; set; }
    public DbSet<Misiune> Misiuni { get; set; }
    public DbSet<Pasager> Pasageri { get; set; }
}