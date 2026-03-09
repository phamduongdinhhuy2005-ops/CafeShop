using Microsoft.EntityFrameworkCore;

namespace WebBanHang_PhamDuongDinhHuy.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Fix warning decimal precision
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Cà Phê", Description = "Các loại cà phê truyền thống và hiện đại" },
                new Category { Id = 2, Name = "Trà", Description = "Trà thượng hạng từ các vùng chè nổi tiếng" },
                new Category { Id = 3, Name = "Bánh Ngọt", Description = "Bánh và dessert đi kèm cà phê" },
                new Category { Id = 4, Name = "Đồ Uống Đặc Biệt", Description = "Các thức uống đặc biệt của quán" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Cà Phê Đen", Price = 25000, Description = "Cà phê đen truyền thống, đậm đà hương vị Việt Nam", ImageUrl = "/images/products/default-coffee.jpg", CategoryId = 1 },
                new Product { Id = 2, Name = "Cà Phê Sữa", Price = 30000, Description = "Cà phê sữa đặc thơm ngon, béo ngậy", ImageUrl = "/images/products/default-coffee.jpg", CategoryId = 1 },
                new Product { Id = 3, Name = "Cappuccino", Price = 55000, Description = "Cappuccino Ý với lớp bọt sữa mịn màng", ImageUrl = "/images/products/default-coffee.jpg", CategoryId = 1 },
                new Product { Id = 4, Name = "Trà Ô Long", Price = 45000, Description = "Trà Ô Long thượng hạng từ Đài Loan", ImageUrl = "/images/products/default-coffee.jpg", CategoryId = 2 }
            );
        }
    }
}