using Microsoft.EntityFrameworkCore;

namespace TeamService.Data
{
    public class TeamDBContext : DbContext
    {
        public TeamDBContext(DbContextOptions<TeamDBContext> options) : base(options)
        {
        }
        public DbSet<Model.Teams> Teams { get; set; }
        public DbSet<Model.TeamMembers> TeamMembers { get; set; }
    }
}
