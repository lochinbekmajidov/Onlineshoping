using Onlineshoping.Models;
using Microsoft.EntityFrameworkCore;

namespace Onlineshoping.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
           
            context.Database.Migrate();

           
            if (!context.Products.Any())
            {
                context.Products.AddRange(
                    new Product { Name = "Laptop", Description = "High performance laptop", Price = 1500 },
                    new Product { Name = "Phone", Description = "Latest model smartphone", Price = 800 },
                    new Product { Name = "Headphones", Description = "Noise cancelling headphones", Price = 200 }
                );
            }

           
            if (!context.Customers.Any())
            {
                context.Customers.AddRange(
                    new Customer { Name  = "Lochinbek", PhoneNumber = "976653737", Debt = 0 },
                    new Customer { Name = "Sadriddin", PhoneNumber = "000037000", Debt = 0 }
                );
            }

       
            if (!context.Accounts.Any())
            {
                context.Accounts.AddRange(
                    new Account { AccountNumber = "ACC001", Balance = 3000 },
                    new Account { AccountNumber = "ACC002", Balance = 1000 }
                );
            }

           
            if (!context.Orders.Any())
            {
                var customer = context.Customers.First();
                var product = context.Products.First();
                
                context.Orders.Add(new Order 
                { 
                    Customer = customer, 
                    Products = new List<Product> { product } 
                });
            }

            context.SaveChanges();
        }
    }
}