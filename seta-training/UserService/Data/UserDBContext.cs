using Microsoft.EntityFrameworkCore;

namespace UserService.Data
{
    public class UserDBContext : DbContext
    {
        public UserDBContext(DbContextOptions<UserDBContext> options) : base(options)
        {

        }

        public DbSet<Model.Users> Users { get; set; }
    }
}
