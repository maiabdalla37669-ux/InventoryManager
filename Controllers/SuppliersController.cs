using InventoryManager.Data;
using InventoryManager.Models;
using InventoryManager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Controllers
{
    public class SuppliersController : Controller
    {
        private readonly AppDbContext _context;
        private const int PageSize = 5;

        public SuppliersController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search, int page = 1)
        {
            var query = _context.Suppliers.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(s => s.Name.Contains(term) || s.Email.Contains(term));
            }

            var totalItems = await query.CountAsync();
            var totalPages = totalItems == 0 ? 0 : (int)Math.Ceiling((double)totalItems / PageSize);
            if (page < 1) page = 1;
            if (totalPages > 0 && page > totalPages) page = totalPages;

            var items = await query
                .OrderBy(s => s.Name)
                .ThenBy(s => s.Id)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .Select(s => new SupplierListItemViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    Email = s.Email,
                    Phone = s.Phone
                })
                .ToListAsync();

            var vm = new SupplierIndexViewModel
            {
                Search = search,
                Items = items,
                Pagination = new PaginationInfo
                {
                    CurrentPage = page,
                    PageSize = PageSize,
                    TotalItems = totalItems
                }
            };

            return View(vm);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var supplier = await _context.Suppliers
                .AsNoTracking()
                .Where(s => s.Id == id)
                .Select(s => new SupplierDetailsViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    Email = s.Email,
                    Phone = s.Phone,
                    ProductCount = s.Products.Count
                })
                .FirstOrDefaultAsync();

            if (supplier == null)
            {
                TempData["ErrorMessage"] = "The requested supplier was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(supplier);
        }

        public IActionResult Create()
        {
            return View(new SupplierFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SupplierFormViewModel vm)
        {
            vm.Name = vm.Name?.Trim() ?? string.Empty;
            vm.Email = vm.Email?.Trim() ?? string.Empty;
            vm.Phone = string.IsNullOrWhiteSpace(vm.Phone) ? null : vm.Phone.Trim();

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var supplier = new Supplier
            {
                Name = vm.Name,
                Email = vm.Email,
                Phone = vm.Phone
            };

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Supplier '{supplier.Name}' was created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var supplier = await _context.Suppliers.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
            if (supplier == null)
            {
                TempData["ErrorMessage"] = "The requested supplier was not found.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new SupplierFormViewModel
            {
                Id = supplier.Id,
                Name = supplier.Name,
                Email = supplier.Email,
                Phone = supplier.Phone
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SupplierFormViewModel vm)
        {
            if (id != vm.Id) return BadRequest();

            vm.Name = vm.Name?.Trim() ?? string.Empty;
            vm.Email = vm.Email?.Trim() ?? string.Empty;
            vm.Phone = string.IsNullOrWhiteSpace(vm.Phone) ? null : vm.Phone.Trim();

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.Id == id);
            if (supplier == null)
            {
                TempData["ErrorMessage"] = "The supplier no longer exists.";
                return RedirectToAction(nameof(Index));
            }

            supplier.Name = vm.Name;
            supplier.Email = vm.Email;
            supplier.Phone = vm.Phone;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Supplier '{supplier.Name}' was updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var supplier = await _context.Suppliers
                .AsNoTracking()
                .Where(s => s.Id == id)
                .Select(s => new SupplierDetailsViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    Email = s.Email,
                    Phone = s.Phone,
                    ProductCount = s.Products.Count
                })
                .FirstOrDefaultAsync();

            if (supplier == null)
            {
                TempData["ErrorMessage"] = "The requested supplier was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(supplier);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var supplier = await _context.Suppliers
                .Include(s => s.Products)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (supplier == null)
            {
                TempData["ErrorMessage"] = "The supplier was not found or has already been deleted.";
                return RedirectToAction(nameof(Index));
            }

            if (supplier.Products.Any())
            {
                TempData["ErrorMessage"] = $"Cannot delete supplier '{supplier.Name}' because {supplier.Products.Count} product(s) are still linked to it.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Supplier '{supplier.Name}' was deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
