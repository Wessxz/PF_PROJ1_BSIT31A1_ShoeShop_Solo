using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShoeShop.Data;
using ShoeShop.Models;
using System.Linq;
using System.Threading.Tasks;

namespace ShoeShop.Controllers
{
    public class ShoeController : Controller
    {
        private readonly AppDbContext _context;

        public ShoeController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Shoe
        public async Task<IActionResult> Index(string searchString, int? supplierId)
        {
            var query = _context.Shoes.Include(s => s.Supplier).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                query = query.Where(s => s.Name.Contains(searchString) || s.Brand.Contains(searchString));
            }

            if (supplierId.HasValue && supplierId.Value > 0)
            {
                query = query.Where(s => s.SupplierId == supplierId.Value);
            }

            ViewBag.Suppliers = new SelectList(await _context.Suppliers.ToListAsync(), "Id", "Name");
            ViewData["CurrentFilter"] = searchString;

            return View(await query.ToListAsync());
        }

        // GET: Shoe/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var shoe = await _context.Shoes
                                     .Include(s => s.Supplier)
                                     .FirstOrDefaultAsync(m => m.Id == id);
            if (shoe == null) return NotFound();

            return View(shoe);
        }

        // GET: Shoe/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Suppliers = new SelectList(await _context.Suppliers.ToListAsync(), "Id", "Name");
            return View();
        }

        // POST: Shoe/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Brand,Price,Stock,SupplierId")] Shoe shoe)
        {
            if (ModelState.IsValid)
            {
                _context.Add(shoe);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Suppliers = new SelectList(await _context.Suppliers.ToListAsync(), "Id", "Name", shoe.SupplierId);
            return View(shoe);
        }

        // GET: Shoe/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var shoe = await _context.Shoes.FindAsync(id);
            if (shoe == null) return NotFound();

            ViewBag.Suppliers = new SelectList(await _context.Suppliers.ToListAsync(), "Id", "Name", shoe.SupplierId);
            return View(shoe);
        }

        // POST: Shoe/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Brand,Price,Stock,SupplierId")] Shoe shoe)
        {
            if (id != shoe.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(shoe);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ShoeExists(shoe.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Suppliers = new SelectList(await _context.Suppliers.ToListAsync(), "Id", "Name", shoe.SupplierId);
            return View(shoe);
        }

        // GET: Shoe/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var shoe = await _context.Shoes
                                     .Include(s => s.Supplier)
                                     .FirstOrDefaultAsync(m => m.Id == id);
            if (shoe == null) return NotFound();

            return View(shoe);
        }

        // POST: Shoe/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var shoe = await _context.Shoes.FindAsync(id);
            if (shoe != null)
            {
                _context.Shoes.Remove(shoe);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ShoeExists(int id) => _context.Shoes.Any(e => e.Id == id);
    }
}
