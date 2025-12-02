using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartWord.Model;



namespace SmartWord.Data
{
    public class APIContext : IdentityDbContext<Usuario>
    {
        public APIContext(DbContextOptions<APIContext> options) : base(options)
        {
        }

        // 🔹 DbSets (tabelas) — inicializados para evitar warnings/erros de nullable
        public DbSet<Carro> Carro { get; set; }
        public DbSet<HistoricoDeRecarga> HistoricoDeRecarga { get; set; }
        public DbSet<ChatbotRequest> ChatbotPergunta { get; set; }
        public DbSet<ChatbotResponse> ChatbotResposta { get; set; }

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
