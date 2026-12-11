using System.ComponentModel.DataAnnotations;

namespace InventoryManager.Models
{
    public class Supplier
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(120)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(254)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? Phone { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
