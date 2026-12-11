using InventoryManager.Data;
using InventoryManager.Models;
using InventoryManager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly AppDbContext _context;
        private const int PageSize = 5;

        public CategoriesController(AppDbContext context)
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
            return PartialView("_CategoryListPartial", vm);
        }

        [HttpGet]
        public async Task<IActionResult> DetailsModal(int id)
        {
            var item = await _context.Categories
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new LookupListItemViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    ProductCount = c.Products.Count
                })
                .FirstOrDefaultAsync();

            if (item == null)
                return NotFound(new { message = "Category not found." });

            return PartialView("_CategoryDetailsModal", item);
        }

        [HttpGet]
        public IActionResult CreateModal()
        {
            return PartialView("_CategoryFormModal", new LookupFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateModal(LookupFormViewModel vm)
        {
            vm.Name = vm.Name?.Trim() ?? string.Empty;
            vm.Description = string.IsNullOrWhiteSpace(vm.Description) ? null : vm.Description.Trim();

            if (!string.IsNullOrEmpty(vm.Name) &&
                await _context.Categories.AsNoTracking().AnyAsync(c => c.Name == vm.Name))
            {
                ModelState.AddModelError(nameof(vm.Name), "A category with this name already exists.");
            }

            if (!ModelState.IsValid)
            {
                Response.StatusCode = 400;
                return PartialView("_CategoryFormModal", vm);
            }

            var entity = new Category
            {
                Name = vm.Name,
                Description = vm.Description
            };

            _context.Categories.Add(entity);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = $"Category '{entity.Name}' created successfully." });
        }

        [HttpGet]
        public async Task<IActionResult> EditModal(int id)
        {
            var entity = await _context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            if (entity == null)
                return NotFound(new { message = "Category not found." });

            var vm = new LookupFormViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description
            };

            return PartialView("_CategoryFormModal", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditModal(LookupFormViewModel vm)
        {
            vm.Name = vm.Name?.Trim() ?? string.Empty;
            vm.Description = string.IsNullOrWhiteSpace(vm.Description) ? null : vm.Description.Trim();

            if (!string.IsNullOrEmpty(vm.Name) &&
                await _context.Categories.AsNoTracking().AnyAsync(c => c.Name == vm.Name && c.Id != vm.Id))
            {
                ModelState.AddModelError(nameof(vm.Name), "Another category already uses this name.");
            }

            if (!ModelState.IsValid)
            {
                Response.StatusCode = 400;
                return PartialView("_CategoryFormModal", vm);
            }

            var entity = await _context.Categories.FirstOrDefaultAsync(c => c.Id == vm.Id);
            if (entity == null)
                return NotFound(new { message = "Category no longer exists." });

            entity.Name = vm.Name;
            entity.Description = vm.Description;
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = $"Category '{entity.Name}' updated successfully." });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAjax(int id)
        {
            var entity = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (entity == null)
                return NotFound(new { success = false, message = "Category not found or already deleted." });

            if (entity.Products.Any())
                return BadRequest(new { success = false, message = $"Cannot delete '{entity.Name}' because {entity.Products.Count} product(s) are linked to this category." });

            _context.Categories.Remove(entity);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = $"Category '{entity.Name}' deleted successfully." });
        }

        private async Task<LookupIndexViewModel> BuildListViewModelAsync(string? search, int page)
        {
            var query = _context.Categories.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(c => c.Name.Contains(term));
            }

            var totalItems = await query.CountAsync();
            var totalPages = totalItems == 0 ? 0 : (int)Math.Ceiling((double)totalItems / PageSize);
            if (page < 1) page = 1;
            if (totalPages > 0 && page > totalPages) page = totalPages;

            var items = await query
                .OrderBy(c => c.Name)
                .ThenBy(c => c.Id)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .Select(c => new LookupListItemViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    ProductCount = c.Products.Count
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
