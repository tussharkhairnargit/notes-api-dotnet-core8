using Microsoft.EntityFrameworkCore;
using noteapp.models.Entities;

namespace noteapp.models.Data
{
    public class ApplicationDbContext :DbContext {

    //   public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options){
    //   }
    //   public DbSet<Entities.Note> Notes { get; set; }

        public ApplicationDbContext(DbContextOptions options) : base(options) { }
        public DbSet <Note> Notes { get; set; } 
    }

}
