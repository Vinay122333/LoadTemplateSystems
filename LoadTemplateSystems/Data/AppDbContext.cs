using LoadTemplateSystems.Models;
using Microsoft.EntityFrameworkCore;

namespace LoadTemplateSystems.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<LoadTemplate> LoadTemplates { get; set; }
        public DbSet<LoadTemplateLine> LoadTemplateLines { get; set; }
        public DbSet<SKU> SKUs { get; set; }
        public DbSet<SKUUOM> SKUUOMs { get; set; }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            
            mb.Entity<LoadTemplate>().ToTable("LoadTemplates");
            mb.Entity<LoadTemplateLine>().ToTable("LoadTemplateLines");
            mb.Entity<SKU>().ToTable("SKUs");
            mb.Entity<SKUUOM>().ToTable("SKUUOMs");

           
            mb.Entity<LoadTemplate>(e =>
            {
                e.Property(x => x.ItemCount).HasPrecision(18, 2);
            });

            mb.Entity<LoadTemplateLine>(e =>
            {
                e.Property(x => x.MonQty).HasPrecision(18, 2);
                e.Property(x => x.TueQty).HasPrecision(18, 2);
                e.Property(x => x.WedQty).HasPrecision(18, 2);
                e.Property(x => x.ThuQty).HasPrecision(18, 2);
                e.Property(x => x.FriQty).HasPrecision(18, 2);
                e.Property(x => x.SatQty).HasPrecision(18, 2);
                e.Property(x => x.SunQty).HasPrecision(18, 2);
            });
        }
    }
}
