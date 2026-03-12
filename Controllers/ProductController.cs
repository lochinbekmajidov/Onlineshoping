using Microsoft.AspNetCore.Mvc;
using Onlineshoping.Data;
using Onlineshoping.Models;
using System.Linq;

namespace Onlineshoping.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var products = _context.Products.ToList();
            return View(products);
        }
    }
}