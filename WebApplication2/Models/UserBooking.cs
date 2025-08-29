using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class UserBooking
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Address { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, Phone]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; }
    }

}
