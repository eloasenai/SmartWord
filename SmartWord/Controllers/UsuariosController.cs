using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartWord.Model;


namespace SmartWord.Data
{
    public class Context : IdentityDbContext<Usuario>
    {
        public Context(DbContextOptions<APIContext> options) : base(options)
        {
        }

        // 🔹 DbSets (tabelas) — inicializados para evitar warnings/erros de nullable
        public DbSet<Carro> Carro { get; set; } = default!;
        public DbSet<HistoricoDeRecarga> HistoricoDeRecarga { get; set; } = default!;
        public DbSet<ChatbotRequest> ChatbotPergunta { get; set; } = default!;
        public DbSet<ChatbotResponse> ChatbotResposta { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Carro>().ToTable("Carros");
            builder.Entity<HistoricoDeRecarga>().ToTable("Historicos");
            builder.Entity<ChatbotRequest>().ToTable("ChatbotPerguntas");
            builder.Entity<ChatbotResponse>().ToTable("ChatbotRespostas");
        }
    }
}
