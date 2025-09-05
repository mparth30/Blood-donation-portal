using System.ComponentModel.DataAnnotations;

namespace BloodDonationPortal.Models
{
    public class Donor
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, Phone]
        public string Phone { get; set; } = string.Empty;

        [Required, StringLength(80)]
        public string City { get; set; } = string.Empty;

        [Required]
        public BloodGroup BloodGroup { get; set; }

        public bool IsAvailable { get; set; } = true;
    }
}
