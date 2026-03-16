namespace webshop2.Models
{
    public class Account
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? PasswordHash { get; set; }
        public string Email { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; }

        public Role Role { get; set; } = null!;
        public int RoleId { get; set; }

        public ICollection<Order>? Orders { get; set; }

        public ICollection<Address>? Addresses { get; set; }
    }
}
