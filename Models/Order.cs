using System;
using System.Collections.Generic;

namespace Onlineshoping.Models
{
    public class Order
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

     
        public Customer Customer { get; set; } = null!; 

        public List<Product> Products { get; set; } = new List<Product>();

        public decimal TotalAmount { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;
    }
}