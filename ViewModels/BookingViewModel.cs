using System.ComponentModel.DataAnnotations;

namespace SmartParking.ViewModels
{
    public class BookingViewModel
    {
        public int SlotId { get; set; }

        public string SlotName { get; set; }

        public string ParkingLotName { get; set; }

        public decimal PricePerHour { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }
    }
}