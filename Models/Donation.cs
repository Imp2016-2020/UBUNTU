using System;
using System.ComponentModel.DataAnnotations;

namespace UBUNTU.Models
{
    public enum DonationCategory
    {
        Clothing,
        AssistiveDevice,
        BabyItems
    }

    public class Donation
    {
        public int Id { get; set; }

        [Required]
        public DonationCategory Category { get; set; }

        [Required]
        [Display(Name = "Item Description")]
        public string ItemDescription { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Condition (e.g., New, Gently Used)")]
        public string Condition { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Size / Age Group (e.g., 6-12 months, Wheelchair size, Medium)")]
        public string SizeOrAge { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Donor Name")]
        public string DonorName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Donor Email")]
        public string DonorEmail { get; set; } = string.Empty;

        [Display(Name = "Pickup Address / Drop-off Location")]
        public string? Location { get; set; }

        public DateTime DateSubmitted { get; set; } = DateTime.Now;
    }
}