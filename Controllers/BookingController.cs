using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Data;
using SmartParking.Models;
using SmartParking.ViewModels;

namespace SmartParking.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Danh sách vị trí đỗ
        public async Task<IActionResult> Index(string search, string status)
        {
            var slots = _context.ParkingSlots
                .Include(x => x.ParkingLot)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                slots = slots.Where(x => x.SlotName.Contains(search));
            }

            if (!string.IsNullOrEmpty(status))
            {
                slots = slots.Where(x => x.Status == status);
            }

            ViewBag.Search = search;
            ViewBag.Status = status;

            return View(await slots.ToListAsync());
        }

        // =================== CREATE ===================

        public async Task<IActionResult> Create(int id)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var slot = await _context.ParkingSlots
                .Include(x => x.ParkingLot)
                .FirstOrDefaultAsync(x => x.SlotId == id);

            if (slot == null)
                return NotFound();

            BookingViewModel vm = new BookingViewModel
            {
                SlotId = slot.SlotId,
                SlotName = slot.SlotName,
                ParkingLotName = slot.ParkingLot.Name,
                PricePerHour = slot.ParkingLot.PricePerHour,
                StartTime = DateTime.Now,
                EndTime = DateTime.Now.AddHours(1)
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingViewModel vm)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            var slot = await _context.ParkingSlots
                .Include(x => x.ParkingLot)
                .FirstOrDefaultAsync(x => x.SlotId == vm.SlotId);

            if (slot == null)
                return NotFound();

            if (slot.Status != "Available")
            {
                TempData["Error"] = "Vị trí này đã được đặt.";
                return RedirectToAction(nameof(Index));
            }

            double totalHours = (vm.EndTime - vm.StartTime).TotalHours;

            if (totalHours <= 0)
            {
                ModelState.AddModelError("", "Thời gian không hợp lệ.");
                return View(vm);
            }

            decimal totalPrice =
                (decimal)totalHours * slot.ParkingLot.PricePerHour;

            Booking booking = new Booking
            {
                UserId = userId.Value,
                SlotId = vm.SlotId,
                StartTime = vm.StartTime,
                EndTime = vm.EndTime,
                TotalPrice = totalPrice,
                Status = "Pending"
            };

            _context.Bookings.Add(booking);

            slot.Status = "Reserved";

            await _context.SaveChangesAsync();

            TempData["Success"] = "Đặt chỗ thành công.";

            return RedirectToAction(nameof(MyBookings));
        }

        // =================== MY BOOKINGS ===================

        public async Task<IActionResult> MyBookings()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            var bookings = await _context.Bookings
                .Include(x => x.ParkingSlot)
                .ThenInclude(x => x.ParkingLot)
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.StartTime)
                .ToListAsync();

            return View(bookings);
        }

        // =================== ADMIN ===================

        public async Task<IActionResult> Manage(string search, string status)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            var bookings = _context.Bookings
                .Include(x => x.User)
                .Include(x => x.ParkingSlot)
                .ThenInclude(x => x.ParkingLot)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                bookings = bookings.Where(x =>
                    x.User.FullName.Contains(search) ||
                    x.ParkingSlot.SlotName.Contains(search));
            }

            if (!string.IsNullOrEmpty(status))
            {
                bookings = bookings.Where(x => x.Status == status);
            }

            ViewBag.Search = search;
            ViewBag.Status = status;

            return View(await bookings.ToListAsync());
        }

        // =================== CANCEL BOOKING ===================

        public async Task<IActionResult> Cancel(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            var booking = await _context.Bookings
                .Include(x => x.ParkingSlot)
                .FirstOrDefaultAsync(x =>
                    x.BookingId == id &&
                    x.UserId == userId);

            if (booking == null)
                return NotFound();

            booking.Status = "Cancelled";

            booking.ParkingSlot.Status = "Available";

            await _context.SaveChangesAsync();

            TempData["Success"] = "Hủy đặt chỗ thành công.";

            return RedirectToAction(nameof(MyBookings));
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var booking = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.ParkingSlot)
                .ThenInclude(s => s.ParkingLot)
                .FirstOrDefaultAsync(b => b.BookingId == id);

            if (booking == null)
                return NotFound();

            return View(booking);
        }
    }
}