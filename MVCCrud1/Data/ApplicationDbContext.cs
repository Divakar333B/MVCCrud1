using Microsoft.EntityFrameworkCore;
using MVCCrud1.Models;

namespace MVCCrud1.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options):base(options)
        {
            
        }
        public DbSet<IPL> IPLTable { get; set; }
    }
}
