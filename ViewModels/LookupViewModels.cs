using System.ComponentModel.DataAnnotations;

namespace InventoryManager.ViewModels
{
    public class LookupListItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int ProductCount { get; set; }
    }

    public class LookupIndexViewModel
    {
        public string? Search { get; set; }
        public List<LookupListItemViewModel> Items { get; set; } = new();
        public PaginationInfo Pagination { get; set; } = new();
    }

    public class LookupFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(80, ErrorMessage = "Name cannot exceed 80 characters.")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(250, ErrorMessage = "Description cannot exceed 250 characters.")]
        public string? Description { get; set; }
    }
}
