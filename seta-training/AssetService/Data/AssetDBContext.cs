using Microsoft.EntityFrameworkCore;

namespace AssetService.Data
{
    public class AssetDBContext : DbContext
    {
        public AssetDBContext(DbContextOptions<AssetDBContext> options) : base(options)
        {
        }
        public DbSet<Model.Folders> Folders { get; set; }
        public DbSet<Model.FolderShares> FolderShares { get; set; }
        public DbSet<Model.Notes> Notes { get; set; }
        public DbSet<Model.NoteShares> NoteShares { get; set; }
    }
}
