



using MiniEshop.Domain.Entities;
using MiniEshop.Infrastructure.Persistence;

namespace MiniEshop.Infrastructure.Data
{
    public static class DbSeeder
    {
        public static void Seed(MiniEshopDbContext context)
        {
            if (context.Categories.Any()) return;

            var categories = new List<Category>
            {
                new Category { Name = "Electronics" },
                new Category { Name = "Books" },
                new Category { Name = "Food" }
            };

            context.Categories.AddRange(categories);
            context.SaveChanges();

            var products = new List<Product>
            {
                new Product { Name = "Laptop", Price = 25000, CategoryId = categories[0].Id },
                new Product { Name = "Phone", Price = 15000, CategoryId = categories[0].Id },
                new Product { Name = "C# Book", Price = 800, CategoryId = categories[1].Id },
                new Product { Name = "Chocolate", Price = 50, CategoryId = categories[2].Id }
            };

            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
}