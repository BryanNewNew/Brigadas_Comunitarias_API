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
        public DbSet<BrigadaEntity> Brigadas { get; set; }
        public DbSet<MembersEntity> Members { get; set; }
    }
}