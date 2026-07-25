using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartParking.Data;
using SmartParking.Models;

namespace SmartParking.Controllers
{
    public class ParkingSlotsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ParkingSlotsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Kiểm tra quyền Admin
        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }

        // Danh sách vị trí (Admin và User đều xem được)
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

        // ================= CREATE =================

        // GET
        public IActionResult Create()
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            ViewBag.ParkingLots = new SelectList(
                _context.ParkingLots,
                "ParkingLotId",
                "Name");

            return View();
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ParkingSlot slot)
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            if (ModelState.IsValid)
            {
                _context.ParkingSlots.Add(slot);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.ParkingLots = new SelectList(
                _context.ParkingLots,
                "ParkingLotId",
                "Name");

            return View(slot);
        }

        // ================= EDIT =================

        // GET
        public async Task<IActionResult> Edit(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            if (id == null)
                return NotFound();

            var slot = await _context.ParkingSlots.FindAsync(id);

            if (slot == null)
                return NotFound();

            ViewBag.ParkingLots = new SelectList(
                _context.ParkingLots,
                "ParkingLotId",
                "Name",
                slot.ParkingLotId);

            return View(slot);
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ParkingSlot slot)
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            if (id != slot.SlotId)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(slot);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.ParkingLots = new SelectList(
                _context.ParkingLots,
                "ParkingLotId",
                "Name",
                slot.ParkingLotId);

            return View(slot);
        }

        // ================= DELETE =================

        // GET
        public async Task<IActionResult> Delete(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            if (id == null)
                return NotFound();

            var slot = await _context.ParkingSlots
                .Include(s => s.ParkingLot)
                .FirstOrDefaultAsync(s => s.SlotId == id);

            if (slot == null)
                return NotFound();

            return View(slot);
        }

        // POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            var slot = await _context.ParkingSlots.FindAsync(id);

            if (slot != null)
            {
                _context.ParkingSlots.Remove(slot);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
        // GET: Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var slot = await _context.ParkingSlots
                .Include(s => s.ParkingLot)
                .FirstOrDefaultAsync(s => s.SlotId == id);

            if (slot == null)
                return NotFound();

            return View(slot);
        }
    }
}