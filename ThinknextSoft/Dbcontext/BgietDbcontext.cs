using Microsoft.EntityFrameworkCore;
using ThinknextSoft.Models;

namespace ThinknextSoft.Dbcontext
{
    public class BgietDbcontext : DbContext
    {
        public BgietDbcontext(DbContextOptions<BgietDbcontext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MasterCollege>().HasKey(c => c.CollegeCode);
            base.OnModelCreating(modelBuilder);
        }
        public DbSet<Ledger> Ledger { get; set; }
        public DbSet<MasterCollege> MasterCollege { get; set; }
    }
}
