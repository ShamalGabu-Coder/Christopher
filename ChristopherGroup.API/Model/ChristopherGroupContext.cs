using Microsoft.EntityFrameworkCore;

namespace ChristopherGroup.API.Model
{
    public class ChristopherGroupContext : DbContext
    {
        public ChristopherGroupContext(DbContextOptions<ChristopherGroupContext> options)
            : base(options)
        {
        }
        public DbSet<User> User { get; set; }
    }
}
