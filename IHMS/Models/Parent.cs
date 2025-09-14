using System.ComponentModel.DataAnnotations;

namespace IHMS.Models
{
    public class Parent
    {
        [Key]
        public int ParentId { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NIC { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }

        public ICollection<Child>? Children { get; set; } // Navigation property
    }
}
