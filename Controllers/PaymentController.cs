using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Data;
using SmartParking.Models;

namespace SmartParking.Controllers
{
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Hiển thị trang thanh toán
        public async Task<IActionResult> Pay(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.ParkingSlot)
                .ThenInclude(s => s.ParkingLot)
                .FirstOrDefaultAsync(b => b.BookingId == id);

            if (booking == null)
                return NotFound();

            return View(booking);
        }

        // Xác nhận thanh toán
        [HttpPost]
        public async Task<IActionResult> ConfirmPayment(int bookingId)
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(x => x.BookingId == bookingId);

            if (booking == null)
                return NotFound();

            Payment payment = new Payment
            {
                BookingId = booking.BookingId,
                Amount = booking.TotalPrice,
                Method = "Tiền mặt",      // Tiếng Việt
                Status = "Đã thanh toán", // Tiếng Việt
                PaymentDate = DateTime.Now
            };

            _context.Payments.Add(payment);

            // Trạng thái Booking vẫn nên để tiếng Anh để chương trình hoạt động
            booking.Status = "Paid";

            await _context.SaveChangesAsync();

            TempData["Success"] = "Thanh toán thành công!";

            return RedirectToAction(nameof(Success));
        }

        // Trang thanh toán thành công
        public IActionResult Success()
        {
            return View();
        }

        // Danh sách thanh toán (Admin)
        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            var payments = await _context.Payments
                .Include(p => p.Booking)
                .ThenInclude(b => b.User)
                .Include(p => p.Booking)
                .ThenInclude(b => b.ParkingSlot)
                .ThenInclude(s => s.ParkingLot)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            return View(payments);
        }
    }
}