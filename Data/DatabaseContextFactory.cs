using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using BackChatHT.Data;

namespace BackChatHT {
    public class DatabaseContextFactory : IDesignTimeDbContextFactory<DatabaseContext> {
        public DatabaseContext CreateDbContext(string[] args) {
            var configuration = new ConfigurationBuilder()
               .SetBasePath(Directory.GetCurrentDirectory())
               .AddJsonFile("appsettings.json")
               .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<DatabaseContext>();
            //optionsBuilder.UseSqlServer(connectionString);            
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=BackChatDB;Trusted_Connection=True;");

            return new DatabaseContext(optionsBuilder.Options);
        }
    }
}