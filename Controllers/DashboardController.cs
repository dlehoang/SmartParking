using Microsoft.AspNetCore.Mvc;
using SmartParking.Data;
using SmartParking.ViewModels;
using Microsoft.AspNetCore.Http;

namespace SmartParking.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }
            DashboardViewModel vm = new DashboardViewModel();

            vm.TotalParkingLots = _context.ParkingLots.Count();
            vm.TotalParkingSlots = _context.ParkingSlots.Count();
            vm.TotalBookings = _context.Bookings.Count();
            vm.TotalPayments = _context.Payments.Count();

            vm.AvailableSlots = _context.ParkingSlots
                .Count(x => x.Status == "Available");

            vm.ReservedSlots = _context.ParkingSlots
                .Count(x => x.Status == "Reserved");

            vm.TotalRevenue = _context.Payments
    .Where(x => x.Status == "Paid"
             || x.Status == "Đã thanh toán")
    .Sum(x => (decimal?)x.Amount) ?? 0;

            return View(vm);
        }
    }
}