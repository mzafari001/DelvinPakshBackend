using DelvinPakhshBackend.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelvinPakhshBackend.Dbcontextes
{
    public class DelvinDB:DbContext
    {
        public DbSet<Product> Products { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlite(@"Data source=DBFiles\delvindb.sqlite");
        }

    }
}