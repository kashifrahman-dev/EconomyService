using System.ComponentModel.DataAnnotations;

namespace EconomyService.DTOs
{
    public class CreditRequest
    {
        [Required(ErrorMessage = "Credit amount is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Credit amount must be greater than zero.")]
        public int Amount { get; set; }

        [Required(ErrorMessage = "Reason is required.")]
        [MinLength(3, ErrorMessage = "Reason must contain at least 3 characters.")]
        [MaxLength(250, ErrorMessage = "Reason cannot exceed 250 characters.")]
        public string Reason { get; set; } = string.Empty;
    }
}