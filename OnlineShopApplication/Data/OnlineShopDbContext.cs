using Microsoft.EntityFrameworkCore;
using OnlineShopApplication.Model;

namespace OnlineShopApplication.Data
{
    internal class OnlineShopDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserOrder> UserOrders {  get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=WIN-FC3GCTFESK2\MSSQLLocalDB;Database=OnlineShop;Trusted_Connection=True;");
        }
    }
}
