using System.Text;
using InventoryManager.Data;
using InventoryManager.Models;
using InventoryManager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;
        private const int PageSize = 5;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search, int? categoryId, int? supplierId, int page = 1)
        {
            var query = BuildFilteredQuery(search, categoryId, supplierId);

            var totalItems = await query.CountAsync();
            var totalPages = totalItems == 0 ? 0 : (int)Math.Ceiling((double)totalItems / PageSize);
            if (page < 1) page = 1;
            if (totalPages > 0 && page > totalPages) page = totalPages;

            var items = await query
                .OrderBy(p => p.Name)
                .ThenBy(p => p.Id)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .Select(p => new ProductListItemViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    SKU = p.SKU,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    CategoryName = p.Category!.Name,
                    BrandName = p.Brand!.Name,
                    SupplierName = p.Supplier!.Name
                })
                .ToListAsync();

            var vm = new ProductIndexViewModel
            {
                Search = search,
                CategoryId = categoryId,
                SupplierId = supplierId,
                Items = items,
                Pagination = new PaginationInfo
                {
                    CurrentPage = page,
                    PageSize = PageSize,
                    TotalItems = totalItems
                },
                Categories = await _context.Categories.AsNoTracking()
                    .OrderBy(c => c.Name)
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                    .ToListAsync(),
                Suppliers = await _context.Suppliers.AsNoTracking()
                    .OrderBy(s => s.Name)
                    .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name })
                    .ToListAsync()
            };

            return View(vm);
        }

        public async Task<IActionResult> ExportCsv(string? search, int? categoryId, int? supplierId)
        {
            var rows = await BuildFilteredQuery(search, categoryId, supplierId)
                .OrderBy(p => p.Name)
                .ThenBy(p => p.Id)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.SKU,
                    p.Price,
                    p.StockQuantity,
                    Category = p.Category!.Name,
                    Brand = p.Brand!.Name,
                    Supplier = p.Supplier!.Name
                })
                .ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("Id,Name,SKU,Price,StockQuantity,Category,Brand,Supplier");
            foreach (var r in rows)
            {
                sb.AppendLine($"{r.Id},\"{EscapeCsv(r.Name)}\",\"{EscapeCsv(r.SKU)}\",{r.Price:F2},{r.StockQuantity},\"{EscapeCsv(r.Category)}\",\"{EscapeCsv(r.Brand)}\",\"{EscapeCsv(r.Supplier)}\"");
            }

            return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", "products-export.csv");
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                TempData["ErrorMessage"] = "The requested product was not found.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new ProductDetailsViewModel
            {
                Id = product.Id,
                Name = product.Name,
                SKU = product.SKU,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                CategoryName = product.Category?.Name ?? string.Empty,
                BrandName = product.Brand?.Name ?? string.Empty,
                SupplierName = product.Supplier?.Name ?? string.Empty
            };

            return View(vm);
        }

        public async Task<IActionResult> Create()
        {
            var vm = new ProductFormViewModel();
            await PopulateDropdownsAsync(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductFormViewModel vm)
        {
            vm.Name = vm.Name?.Trim() ?? string.Empty;
            vm.SKU = vm.SKU?.Trim() ?? string.Empty;

            if (!string.IsNullOrEmpty(vm.SKU) &&
                await _context.Products.AsNoTracking().AnyAsync(p => p.SKU == vm.SKU))
            {
                ModelState.AddModelError(nameof(vm.SKU), "A product with this SKU already exists.");
            }

            await ValidateForeignKeysAsync(vm);

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(vm);
                return View(vm);
            }

            var product = new Product
            {
                Name = vm.Name,
                SKU = vm.SKU,
                Price = vm.Price,
                StockQuantity = vm.StockQuantity,
                CategoryId = vm.CategoryId!.Value,
                BrandId = vm.BrandId!.Value,
                SupplierId = vm.SupplierId!.Value
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Product '{product.Name}' was created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
            {
                TempData["ErrorMessage"] = "The requested product was not found.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new ProductFormViewModel
            {
                Id = product.Id,
                Name = product.Name,
                SKU = product.SKU,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                CategoryId = product.CategoryId,
                BrandId = product.BrandId,
                SupplierId = product.SupplierId
            };

            await PopulateDropdownsAsync(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductFormViewModel vm)
        {
            if (id != vm.Id) return BadRequest();

            vm.Name = vm.Name?.Trim() ?? string.Empty;
            vm.SKU = vm.SKU?.Trim() ?? string.Empty;

            if (!string.IsNullOrEmpty(vm.SKU) &&
                await _context.Products.AsNoTracking().AnyAsync(p => p.SKU == vm.SKU && p.Id != id))
            {
                ModelState.AddModelError(nameof(vm.SKU), "Another product already uses this SKU.");
            }

            await ValidateForeignKeysAsync(vm);

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(vm);
                return View(vm);
            }

            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
            {
                TempData["ErrorMessage"] = "The product no longer exists.";
                return RedirectToAction(nameof(Index));
            }

            product.Name = vm.Name;
            product.SKU = vm.SKU;
            product.Price = vm.Price;
            product.StockQuantity = vm.StockQuantity;
            product.CategoryId = vm.CategoryId!.Value;
            product.BrandId = vm.BrandId!.Value;
            product.SupplierId = vm.SupplierId!.Value;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Product '{product.Name}' was updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                TempData["ErrorMessage"] = "The requested product was not found.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new ProductDetailsViewModel
            {
                Id = product.Id,
                Name = product.Name,
                SKU = product.SKU,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                CategoryName = product.Category?.Name ?? string.Empty,
                BrandName = product.Brand?.Name ?? string.Empty,
                SupplierName = product.Supplier?.Name ?? string.Empty
            };

            return View(vm);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
            {
                TempData["ErrorMessage"] = "The product was not found or has already been deleted.";
                return RedirectToAction(nameof(Index));
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Product '{product.Name}' was deleted.";
            return RedirectToAction(nameof(Index));
        }

        private IQueryable<Product> BuildFilteredQuery(string? search, int? categoryId, int? supplierId)
        {
            var query = _context.Products.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(p => p.Name.Contains(term) || p.SKU.Contains(term));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            if (supplierId.HasValue)
            {
                query = query.Where(p => p.SupplierId == supplierId.Value);
            }

            return query;
        }

        private async Task PopulateDropdownsAsync(ProductFormViewModel vm)
        {
            vm.Categories = await _context.Categories.AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToListAsync();

            vm.Brands = await _context.Brands.AsNoTracking()
                .OrderBy(b => b.Name)
                .Select(b => new SelectListItem { Value = b.Id.ToString(), Text = b.Name })
                .ToListAsync();

            vm.Suppliers = await _context.Suppliers.AsNoTracking()
                .OrderBy(s => s.Name)
                .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name })
                .ToListAsync();
        }

        private async Task ValidateForeignKeysAsync(ProductFormViewModel vm)
        {
            if (vm.CategoryId.HasValue && !await _context.Categories.AsNoTracking().AnyAsync(c => c.Id == vm.CategoryId.Value))
                ModelState.AddModelError(nameof(vm.CategoryId), "Selected category does not exist.");

            if (vm.BrandId.HasValue && !await _context.Brands.AsNoTracking().AnyAsync(b => b.Id == vm.BrandId.Value))
                ModelState.AddModelError(nameof(vm.BrandId), "Selected brand does not exist.");

            if (vm.SupplierId.HasValue && !await _context.Suppliers.AsNoTracking().AnyAsync(s => s.Id == vm.SupplierId.Value))
                ModelState.AddModelError(nameof(vm.SupplierId), "Selected supplier does not exist.");
        }

        private static string EscapeCsv(string value) => value.Replace("\"", "\"\"");
    }
}
