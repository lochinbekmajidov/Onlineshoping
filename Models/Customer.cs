using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Onlineshoping.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;


        public string PhoneNumber { get; set; } = string.Empty;

        public decimal Debt { get; set; } = 0;

        public decimal MaxDebt { get; set; } = 0;

        public DateTime DebtDeadline { get; set; } = DateTime.Now.AddMonths(1);

        public List<Order> Orders { get; set; } = new List<Order>();
    }
}