using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Data;
using SmartParking.Models;

namespace SmartParking.Controllers
{
    public class ParkingLotsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ParkingLotsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Kiểm tra quyền Admin
        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }

        // Hiển thị danh sách
        public async Task<IActionResult> Index(string search)
        {
            var parkingLots = from p in _context.ParkingLots
                              select p;

            if (!string.IsNullOrEmpty(search))
            {
                parkingLots = parkingLots.Where(x =>
                    x.Name.Contains(search) ||
                    x.Address.Contains(search));
            }

            ViewBag.Search = search;

            return View(await parkingLots.ToListAsync());
        }

        // ================= CREATE =================

        // GET
        public IActionResult Create()
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            return View();
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ParkingLot parkingLot)
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            if (ModelState.IsValid)
            {
                _context.ParkingLots.Add(parkingLot);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(parkingLot);
        }

        // ================= EDIT =================

        // GET
        public async Task<IActionResult> Edit(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            if (id == null)
                return NotFound();

            var parkingLot = await _context.ParkingLots.FindAsync(id);

            if (parkingLot == null)
                return NotFound();

            return View(parkingLot);
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ParkingLot parkingLot)
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            if (id != parkingLot.ParkingLotId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(parkingLot);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.ParkingLots.Any(e => e.ParkingLotId == parkingLot.ParkingLotId))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(parkingLot);
        }

        // ================= DELETE =================

        // GET
        public async Task<IActionResult> Delete(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            if (id == null)
                return NotFound();

            var parkingLot = await _context.ParkingLots
                .FirstOrDefaultAsync(m => m.ParkingLotId == id);

            if (parkingLot == null)
                return NotFound();

            return View(parkingLot);
        }

        // POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            var parkingLot = await _context.ParkingLots.FindAsync(id);

            if (parkingLot != null)
            {
                _context.ParkingLots.Remove(parkingLot);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // ================= DETAILS =================

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var parkingLot = await _context.ParkingLots
                .FirstOrDefaultAsync(m => m.ParkingLotId == id);

            if (parkingLot == null)
                return NotFound();

            return View(parkingLot);
        }
    }
}