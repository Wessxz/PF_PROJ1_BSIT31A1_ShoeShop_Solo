using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShoeShop.Data;
using ShoeShop.Models;
using System.Linq;
using System.Threading.Tasks;

namespace ShoeShop.Controllers
{
    public class PurchaseOrderController : Controller
    {
        private readonly AppDbContext _context;

        public PurchaseOrderController(AppDbContext context)
        {
            _context = context;
        }

        // 📄 Index
        public async Task<IActionResult> Index()
        {
            var orders = await _context.PurchaseOrders
                .Include(p => p.Shoe)
                .Include(p => p.Supplier)
                .ToListAsync();
            return View(orders);
        }

        // ➕ Create GET
        public IActionResult Create()
        {
            ViewData["Shoes"] = new SelectList(_context.Shoes, "Id", "Name");
            ViewData["Suppliers"] = new SelectList(_context.Suppliers, "Id", "Name");
            return View();
        }

        // ➕ Create POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PurchaseOrder po)
        {
            if (ModelState.IsValid)
            {
                po.Status = "Pending";
                _context.Add(po);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Purchase order created successfully.";
                return RedirectToAction(nameof(Index));
            }

            ViewData["Shoes"] = new SelectList(_context.Shoes, "Id", "Name", po.ShoeId);
            ViewData["Suppliers"] = new SelectList(_context.Suppliers, "Id", "Name", po.SupplierId);
            return View(po);
        }

        // ✅ Receive POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Receive(int id)
        {
            var po = await _context.PurchaseOrders
                .Include(p => p.Shoe)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (po == null) return NotFound();

            if (po.Status == "Completed")
            {
                TempData["Message"] = "Purchase order already received.";
                return RedirectToAction(nameof(Index));
            }

            if (po.Shoe != null)
                po.Shoe.Stock += po.Quantity;

            po.Status = "Completed";
            await _context.SaveChangesAsync();

            TempData["Message"] = "Purchase order received and stock updated.";
            return RedirectToAction(nameof(Index));
        }
    }
}
    