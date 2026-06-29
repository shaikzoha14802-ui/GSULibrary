using Microsoft.EntityFrameworkCore;

namespace GSULibrary.Models
{
    public class GSUBookContext : DbContext
    {
        public GSUBookContext(DbContextOptions<GSUBookContext> options) : base(options)
        {
        }

        // Connects your C# model structure to the database table entity
        public DbSet<GSUBook> Books { get; set; } = null!;
    }
}