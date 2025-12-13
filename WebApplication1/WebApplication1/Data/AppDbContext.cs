using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using WebApplication1.Entity;

namespace WebApplication1.Data
{
    public class AppDbContext:DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>(p => 
            {
                p.ToTable("Products");
                p.HasKey(x => x.Id);
                p.Property(x => x.Name).HasMaxLength(50).IsRequired();
                p.Property(x => x.Sku).HasColumnType("varchar").HasMaxLength(50).IsRequired();
                p.HasOne(x => x.Category)
                   .WithMany(c => c.Products)
                     .HasForeignKey(x => x.CategoryId);
                p.Property(x => x.Price).HasPrecision(18, 2);

            });
                
            modelBuilder.Entity<Category>(c =>
            {
                c.ToTable("Categories");
                c.HasKey(x => x.Id);
                c.Property(x => x.CategoryName).HasColumnType("varchar").HasMaxLength(60).IsRequired();
                c.Property(x => x.Description).HasColumnType("varchar").HasMaxLength(150);
            });

            modelBuilder.Entity<User>(u => 
            {
               
                u.ToTable("Users");
            });


            modelBuilder.Entity<UserPermission>(up =>
            {
                up.ToTable("UserPermissions");
                up.HasKey(x => new {x.UserId,x.PermissionId});
               
               
            });
        }
    }
}
