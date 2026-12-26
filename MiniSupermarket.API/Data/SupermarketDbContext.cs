using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Data: Nhóm hàng Tiệm Thực phẩm Hữu cơ Pure Food
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Rau củ quả hữu cơ", Description = "Rau ăn lá, củ quả tươi canh tác VietGAP / Organic" },
                new Category { CategoryId = 2, CategoryName = "Trái cây theo mùa", Description = "Trái cây sạch thu hoạch trong ngày" },
                new Category { CategoryId = 3, CategoryName = "Ngũ cốc & Hạt dinh dưỡng", Description = "Yến mạch, hạt chia, hạnh nhân nguyên cám" },
                new Category { CategoryId = 4, CategoryName = "Thịt, cá & Trứng sạch", Description = "Thực phẩm tươi sống truy xuất nguồn gốc" },
                new Category { CategoryId = 5, CategoryName = "Sữa hạt & Đồ uống thiên nhiên", Description = "Sữa hạnh nhân, óc chó, trà thảo mộc không đường" }
            );

            // Seed Data: Sản phẩm mẫu (có Barcode để test quét ở FormPOS)
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "PF001", ProductName = "Cải bó xôi hữu cơ Đà Lạt (300g)", Price = 35000, StockQuantity = 40, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "PF002", ProductName = "Bơ sáp 034 Đắk Lắk (1kg)", Price = 75000, StockQuantity = 25, CategoryId = 2 },
                new Product { ProductId = 3, Barcode = "PF003", ProductName = "Yến mạch hữu cơ nguyên cám Úc (500g)", Price = 95000, StockQuantity = 30, CategoryId = 3 },
                new Product { ProductId = 4, Barcode = "PF004", ProductName = "Trứng gà ta thả vườn (Hộp 10 quả)", Price = 48000, StockQuantity = 50, CategoryId = 4 },
                new Product { ProductId = 5, Barcode = "PF005", ProductName = "Sữa hạt hạnh nhân không đường (1L)", Price = 65000, StockQuantity = 20, CategoryId = 5 }
            );

            // Seed Data: Khách hàng thân thiết
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Minh Anh", PhoneNumber = "0901234567", Address = "Quận 9, TP.HCM", RewardPoints = 150, MembershipRank = "Vàng" },
                new Customer { CustomerId = 2, CustomerName = "Trần Hoàng Nam", PhoneNumber = "0912345678", Address = "Thủ Đức, TP.HCM", RewardPoints = 60, MembershipRank = "Bạc" },
                new Customer { CustomerId = 3, CustomerName = "Lê Thị Bảo Ngọc", PhoneNumber = "0987654321", Address = "Quận 1, TP.HCM", RewardPoints = 20, MembershipRank = "Đồng" }
            );
        }
    }
}