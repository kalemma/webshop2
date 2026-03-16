using System.Security.Principal;

namespace webshop2.Models
{
    public class Role
    {
        public int RoleId { get; set; }
        public required string RoleName { get; set; }

        public ICollection<Account> Accounts { get; set; } = null!;
    }
}
