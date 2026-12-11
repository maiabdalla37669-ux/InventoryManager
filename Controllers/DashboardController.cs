using InventoryManager.Data;
using InventoryManager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new DashboardViewModel
            {
                TotalProducts = await _context.Products.AsNoTracking().CountAsync(),
                TotalSuppliers = await _context.Suppliers.AsNoTracking().CountAsync(),
                TotalCategories = await _context.Categories.AsNoTracking().CountAsync(),
                TotalBrands = await _context.Brands.AsNoTracking().CountAsync(),
                LowStockProducts = await _context.Products
                    .AsNoTracking()
                    .Where(p => p.StockQuantity <= 5)
                    .OrderBy(p => p.StockQuantity)
                    .ThenBy(p => p.Id)
                    .Take(5)
                    .Select(p => new LowStockProductItem
                    {
                        Id = p.Id,
                        Name = p.Name,
                        SKU = p.SKU,
                        StockQuantity = p.StockQuantity
                    })
                    .ToListAsync()
            };

            return View(vm);
        }
    }
}
