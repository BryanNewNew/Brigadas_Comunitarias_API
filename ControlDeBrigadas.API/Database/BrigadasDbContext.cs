using ControlDeBrigadas.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace ControlDeBrigadas.API.Database
{
    public class BrigadasDbContext : DbContext
    {
        public BrigadasDbContext(DbContextOptions options) : base(options)
        {
            
        }

        //TODO: Agregar DbSet de las entidades osea tablas
        DbSet<BrigadaEntity> Brigadas { get; set; }
    }
}