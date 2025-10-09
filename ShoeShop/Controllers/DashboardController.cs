using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoeShop.Data;
using System.Threading.Tasks;

namespace ShoeShop.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;
        public DashboardController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var totalShoes = await _context.Shoes.CountAsync();
            var totalStock = await _context.Shoes.SumAsync(s => s.Stock);
            var brandCount = await _context.Shoes.Select(s => s.Brand).Distinct().CountAsync();
            var supplierCount = await _context.Suppliers.CountAsync();

            ViewBag.TotalShoes = totalShoes;
            ViewBag.TotalStock = totalStock;
            ViewBag.BrandCount = brandCount;
            ViewBag.SupplierCount = supplierCount;

            return View();
        }
    }
}
