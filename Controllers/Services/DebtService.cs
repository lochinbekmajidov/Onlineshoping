using Onlineshoping.Data;
using Onlineshoping.Models;

namespace Onlineshoping.Services
{
    public class DebtService
    {
        private readonly AppDbContext _context;

        public DebtService(AppDbContext context)
        {
            _context = context;
        }

        
        public void AddDebt(Customer customer, decimal amount)
        {
            customer.Debt += amount;
            _context.Customers.Update(customer);
        }

     
        public void ApplyInterest(Customer customer)
        {
            decimal interestRate = 0.05m; 
            customer.Debt += customer.Debt * interestRate;
            _context.Customers.Update(customer);
        }
    }
}