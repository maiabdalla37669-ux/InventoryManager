using InventoryManager.Data;
using InventoryManager.Models;
using InventoryManager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Controllers
{
    public class BrandsController : Controller
    {
        private readonly AppDbContext _context;
        private const int PageSize = 5;

        public BrandsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search, int page = 1)
        {
            var vm = await BuildListViewModelAsync(search, page);
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> ListPartial(string? search, int page = 1)
        {
            var vm = await BuildListViewModelAsync(search, page);
            return PartialView("_BrandListPartial", vm);
        }

        [HttpGet]
        public async Task<IActionResult> DetailsModal(int id)
        {
            var item = await _context.Brands
                .AsNoTracking()
                .Where(b => b.Id == id)
                .Select(b => new LookupListItemViewModel
                {
                    Id = b.Id,
                    Name = b.Name,
                    Description = b.Description,
                    ProductCount = b.Products.Count
                })
                .FirstOrDefaultAsync();

            if (item == null)
                return NotFound(new { message = "Brand not found." });

            return PartialView("_BrandDetailsModal", item);
        }

        [HttpGet]
        public IActionResult CreateModal()
        {
            return PartialView("_BrandFormModal", new LookupFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateModal(LookupFormViewModel vm)
        {
            vm.Name = vm.Name?.Trim() ?? string.Empty;
            vm.Description = string.IsNullOrWhiteSpace(vm.Description) ? null : vm.Description.Trim();

            if (!string.IsNullOrEmpty(vm.Name) &&
                await _context.Brands.AsNoTracking().AnyAsync(b => b.Name == vm.Name))
            {
                ModelState.AddModelError(nameof(vm.Name), "A brand with this name already exists.");
            }

            if (!ModelState.IsValid)
            {
                Response.StatusCode = 400;
                return PartialView("_BrandFormModal", vm);
            }

            var entity = new Brand
            {
                Name = vm.Name,
                Description = vm.Description
            };

            _context.Brands.Add(entity);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = $"Brand '{entity.Name}' created successfully." });
        }

        [HttpGet]
        public async Task<IActionResult> EditModal(int id)
        {
            var entity = await _context.Brands.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
            if (entity == null)
                return NotFound(new { message = "Brand not found." });

            var vm = new LookupFormViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description
            };

            return PartialView("_BrandFormModal", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditModal(LookupFormViewModel vm)
        {
            vm.Name = vm.Name?.Trim() ?? string.Empty;
            vm.Description = string.IsNullOrWhiteSpace(vm.Description) ? null : vm.Description.Trim();

            if (!string.IsNullOrEmpty(vm.Name) &&
                await _context.Brands.AsNoTracking().AnyAsync(b => b.Name == vm.Name && b.Id != vm.Id))
            {
                ModelState.AddModelError(nameof(vm.Name), "Another brand already uses this name.");
            }

            if (!ModelState.IsValid)
            {
                Response.StatusCode = 400;
                return PartialView("_BrandFormModal", vm);
            }

            var entity = await _context.Brands.FirstOrDefaultAsync(b => b.Id == vm.Id);
            if (entity == null)
                return NotFound(new { message = "Brand no longer exists." });

            entity.Name = vm.Name;
            entity.Description = vm.Description;
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = $"Brand '{entity.Name}' updated successfully." });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAjax(int id)
        {
            var entity = await _context.Brands
                .Include(b => b.Products)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (entity == null)
                return NotFound(new { success = false, message = "Brand not found or already deleted." });

            if (entity.Products.Any())
                return BadRequest(new { success = false, message = $"Cannot delete '{entity.Name}' because {entity.Products.Count} product(s) are linked to this brand." });

            _context.Brands.Remove(entity);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = $"Brand '{entity.Name}' deleted successfully." });
        }

        private async Task<LookupIndexViewModel> BuildListViewModelAsync(string? search, int page)
        {
            var query = _context.Brands.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(b => b.Name.Contains(term));
            }

            var totalItems = await query.CountAsync();
            var totalPages = totalItems == 0 ? 0 : (int)Math.Ceiling((double)totalItems / PageSize);
            if (page < 1) page = 1;
            if (totalPages > 0 && page > totalPages) page = totalPages;

            var items = await query
                .OrderBy(b => b.Name)
                .ThenBy(b => b.Id)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .Select(b => new LookupListItemViewModel
                {
                    Id = b.Id,
                    Name = b.Name,
                    Description = b.Description,
                    ProductCount = b.Products.Count
                })
                .ToListAsync();

            return new LookupIndexViewModel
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
        }
    }
}
