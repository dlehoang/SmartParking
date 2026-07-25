using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartParking.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        public int BookingId { get; set; }

        public decimal Amount { get; set; }

        public string Method { get; set; } = "Cash";

        public string Status { get; set; } = "Pending";

        public DateTime PaymentDate { get; set; }

        [ForeignKey("BookingId")]
        public Booking? Booking { get; set; }
    }
}