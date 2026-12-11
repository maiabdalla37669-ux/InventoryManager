using System.ComponentModel.DataAnnotations;

namespace InventoryManager.ViewModels
{
    public class SupplierListItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
    }

    public class SupplierIndexViewModel
    {
        public string? Search { get; set; }
        public List<SupplierListItemViewModel> Items { get; set; } = new();
        public PaginationInfo Pagination { get; set; } = new();
    }

    public class SupplierFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Supplier name is required.")]
        [MaxLength(120, ErrorMessage = "Name cannot exceed 120 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [MaxLength(254, ErrorMessage = "Email cannot exceed 254 characters.")]
        public string Email { get; set; } = string.Empty;

        [MaxLength(30, ErrorMessage = "Phone cannot exceed 30 characters.")]
        public string? Phone { get; set; }
    }

    public class SupplierDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public int ProductCount { get; set; }
    }
}
