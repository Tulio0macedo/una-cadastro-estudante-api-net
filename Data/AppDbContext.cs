using Microsoft.EntityFrameworkCore;

namespace CadastroEstudanteApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
    
    public DbSet<models.Estudante> Estudantes {get; set;}
    
    }
}