using Microsoft.EntityFrameworkCore;

namespace WebApplication3.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<AppUser> AppUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder) 
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().ToTable("Products");

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .Property(p => p.Stock)
                .HasDefaultValue(0);

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Price = 1200m, Stock = 10, ImagePath = "laptop.jpg" },
                new Product { Id = 2, Name = "Headphones", Price = 150m, Stock = 20, ImagePath = "headphones.jpg" },
                new Product { Id = 3, Name = "Mouse", Price = 40m, Stock = 30, ImagePath = "mouse.jpg" },
                new Product { Id = 4, Name = "Charger", Price = 25m, Stock = 50, ImagePath = "charger.jpg" },
                new Product { Id = 5, Name = "iPad", Price = 500m, Stock = 15, ImagePath = "ipad.jpg" }
            );

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Product)
                .WithMany()
                .HasForeignKey(o => o.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasOne(o => o.Customer)
                      .WithMany()
                      .HasForeignKey(o => o.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);

            });

            modelBuilder.Entity<AppUser>().ToTable("AppUsers");
        }
    }
}