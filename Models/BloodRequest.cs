using System.ComponentModel.DataAnnotations;

namespace BloodDonationPortal.Models
{
    public class BloodRequest
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string PatientName { get; set; } = string.Empty;

        [Required, StringLength(120)]
        public string Hospital { get; set; } = string.Empty;

        [Required, StringLength(80)]
        public string City { get; set; } = string.Empty;

        [Required]
        public BloodGroup BloodGroup { get; set; }

        [Range(1, 10)]
        public int UnitsNeeded { get; set; } = 1;

        [Required, Phone]
        public string ContactPhone { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime NeededBy { get; set; } = DateTime.Today;
    }
}
