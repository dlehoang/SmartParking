using Microsoft.AspNetCore.Mvc;
using SmartParking.Data;

namespace SmartParking.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalLots = _context.ParkingLots.Count();
            ViewBag.TotalSlots = _context.ParkingSlots.Count();
            ViewBag.TotalBookings = _context.Bookings.Count();
            ViewBag.TotalPayments = _context.Payments.Count();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}