using System;
using System.ComponentModel.DataAnnotations;

namespace UBUNTU.Models
{
    public class RequestItem
    {
        public int Id { get; set; }

        [Required]
        public DonationCategory Category { get; set; }

        [Required]
        [Display(Name = "What do you need?")]
        public string NeededItem { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Size / Age / Specific Needs")]
        public string SizeOrAge { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Recipient / Parent Name")]
        public string RecipientName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Contact Email")]
        public string ContactEmail { get; set; } = string.Empty;

        [Display(Name = "Delivery Address / Area")]
        public string? DeliveryAddress { get; set; }

        public DateTime DateRequested { get; set; } = DateTime.Now;
    }
}