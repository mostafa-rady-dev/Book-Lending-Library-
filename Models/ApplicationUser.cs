using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        public ICollection<Borrow> Borrows { get; set; } = new List<Borrow>();

        public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
    }
}
