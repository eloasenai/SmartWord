using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartWord.Model;

namespace SmartWord.Data
{

    public class APIContext : IdentityDbContext<Usuario>
    {
        public APIContext(DbContextOptions<APIContext> options) : base(options)
        { }
        // DbSet



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Tabelas

        }

public DbSet<SmartWord.Model.Carro> Carro { get; set; } = default!;

public DbSet<SmartWord.Model.HistoricoDeRecarga> HistoricoDeRecarga { get; set; } = default!;
    }
}
