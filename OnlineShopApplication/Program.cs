using Microsoft.EntityFrameworkCore;
using OnlineShopApplication.Data;
using OnlineShopApplication.Model;

var context = new OnlineShopDbContext();
context.Database.EnsureCreated();

var product1 = new Product { Name = "Basketball", Price = 5, CategoryType = "Sports", };
context.Products.Add(product1);
context.SaveChanges();

var sportsProduct = context.Products
                    .Where(t => t.CategoryType == "Sports").ToList();
foreach(var prod in sportsProduct)
{
    Console.WriteLine($"Name : {prod.Name} Price: {prod.Price}");
}

Console.ReadLine();