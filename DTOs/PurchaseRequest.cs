using System.ComponentModel.DataAnnotations;

namespace EconomyService.DTOs
{
    public class PurchaseRequest
    {
        [Required(ErrorMessage = "Purchase cost is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Purchase cost must be greater than zero.")]
        public int Cost { get; set; }

        [Required(ErrorMessage = "Item name is required.")]
        [MinLength(2, ErrorMessage = "Item name must contain at least 2 characters.")]
        [MaxLength(100, ErrorMessage = "Item name cannot exceed 100 characters.")]
        public string ItemName { get; set; } = string.Empty;
    }
}