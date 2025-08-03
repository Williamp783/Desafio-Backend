using BackChatHT.Modelos;
using Microsoft.EntityFrameworkCore;

namespace BackChatHT.Data {
    public class DatabaseContext : DbContext {
        public DatabaseContext(DbContextOptions<DatabaseContext> options)
            : base(options) { }

        public DbSet<Mensagem> Mensagens { get; set; }
        public DbSet<Bot> Bots { get; set; }
    }
}