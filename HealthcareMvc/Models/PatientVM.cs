using System.ComponentModel.DataAnnotations;

namespace HealthcareMVC.Models
{
    public class PatientVM
    {
        [Key]
        public int PatientId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(1, 120)]
        public int Age { get; set; }

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public ICollection<AppointmentVM>? Appointments { get; set; }

        public ICollection<BillingVM>? Billings { get; set; }

    }
}
