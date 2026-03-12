using Microsoft.EntityFrameworkCore;
using Onlineshoping.Data;
using Onlineshoping.Models;
using System;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=OnlineShop.db"));


builder.Services.AddControllersWithViews();

var app = builder.Build();


app.UseStaticFiles();
app.UseRouting();


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    db.Database.EnsureCreated();

    if (!db.Customers.Any())
    {
 
        var customer1 = new Customer { Name = "Ali", PhoneNumber = "123456789" };
        var customer2 = new Customer {Name= "Sara", PhoneNumber = "976653737" };

        db.Customers.AddRange(customer1, customer2);

    
        var product1 = new Product { Name = "Laptop", Price = 1200m };
        var product2 = new Product { Name = "Mouse", Price = 50m };
        var product3 = new Product { Name = "Keyboard", Price = 100m };

        db.Products.AddRange(product1, product2, product3);

        db.SaveChanges();
        
        var order1 = new Order
        {
            CustomerId = customer1.Id,
            Products = new List<Product> { product1, product2 },
            TotalAmount = 1250m,
            OrderDate = DateTime.Now
        };

        var order2 = new Order
        {
            CustomerId = customer2.Id,
            Products = new List<Product> { product3 },
            TotalAmount = 100m,
            OrderDate = DateTime.Now
        };

        db.Orders.AddRange(order1, order2);

        db.SaveChanges();
    }
}


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Customer}/{action=Index}/{id?}");

app.Run();