using System.ComponentModel.DataAnnotations;

namespace SmartParking.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public string Phone { get; set; }

        public string Role { get; set; } = "User";

        public ICollection<Vehicle>? Vehicles { get; set; }

        public ICollection<Booking>? Bookings { get; set; }
    }
}