using Microsoft.AspNetCore.Mvc;
using Onlineshoping.Data;
using Onlineshoping.Models;
using System.Linq;

namespace Onlineshoping.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext _context;
        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var orders = _context.Orders.ToList();
            return View(orders);
        }
    }
}