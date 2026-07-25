using System.ComponentModel.DataAnnotations;

namespace SmartParking.Models
{
    public class ParkingLot
    {
        [Key]
        public int ParkingLotId { get; set; }

        [Required]
        public string Name { get; set; }

        public string Address { get; set; }

        public decimal PricePerHour { get; set; }

        public string? ImageUrl { get; set; }

        public ICollection<ParkingSlot>? ParkingSlots { get; set; }
    }
}