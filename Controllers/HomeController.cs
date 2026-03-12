using Microsoft.AspNetCore.Mvc;
using Onlineshoping.Data;
using Onlineshoping.Models;
using System.Linq;

namespace Onlineshoping.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            
            var products = _context.Products.ToList();

          
            if (!products.Any())
            {
                var product1 = new Product { Name = "Laptop", Description = "Gaming Laptop", Price = 1200m };
                var product2 = new Product { Name = "Mouse", Description = "Wireless Mouse", Price = 50m };
                var product3 = new Product { Name = "Keyboard", Description = "Mechanical Keyboard", Price = 100m };
                
                _context.Products.AddRange(product1, product2, product3);
                _context.SaveChanges();

                products = _context.Products.ToList();
            }

            return View(products);
        }
    }
}