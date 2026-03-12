namespace Onlineshoping.Models
{
    public class Account
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = null!;
        public decimal Balance { get; set; }
    }
}