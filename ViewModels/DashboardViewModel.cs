namespace SmartParking.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalParkingLots { get; set; }

        public int TotalParkingSlots { get; set; }

        public int AvailableSlots { get; set; }

        public int ReservedSlots { get; set; }

        public int TotalBookings { get; set; }

        public int TotalPayments { get; set; }

        public decimal TotalRevenue { get; set; }
    }
}