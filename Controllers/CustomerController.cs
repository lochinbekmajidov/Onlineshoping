using Microsoft.AspNetCore.Mvc;
using Onlineshoping.Data;
using Onlineshoping.Models;
using System.Linq;

namespace Onlineshoping.Controllers
{
    public class CustomerController : Controller
    {
        private readonly AppDbContext _context;
        public CustomerController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var customers = _context.Customers.ToList();
            return View(customers);
        }
    }
}