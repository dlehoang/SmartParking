using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartParking.Models
{
    public class ParkingSlot
    {
        [Key]
        public int SlotId { get; set; }

        [Required]
        public string SlotName { get; set; }

        [Required]
        public string Status { get; set; } = "Available";

        [Required]
        public int ParkingLotId { get; set; }

        [ForeignKey("ParkingLotId")]
        public ParkingLot? ParkingLot { get; set; }
        public ICollection<Booking>? Bookings { get; set; }
    }
}