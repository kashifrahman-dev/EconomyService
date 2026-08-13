using System.ComponentModel.DataAnnotations;

namespace EconomyService.DTOs
{
    public class ClaimRewardRequest
    {
        [Required(ErrorMessage = "Reward ID is required.")]
        [MinLength(2, ErrorMessage = "Reward ID must contain at least 2 characters.")]
        [MaxLength(100, ErrorMessage = "Reward ID cannot exceed 100 characters.")]
        public string RewardId { get; set; } = string.Empty;
    }
}