using System.ComponentModel.DataAnnotations;

namespace HealthcareMVC.DTOs.Doctor
{
    public class UpdateDoctorDto
    {
        public int DoctorId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(25, 100)]
        public int Age { get; set; }

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        public string Specialization { get; set; } = string.Empty;

        [Required]
        public string Qualification { get; set; } = string.Empty;

        [Required]
        [Range(0, 60)]
        public int Experience { get; set; }
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public int DepartmentId { get; set; }

        [Required]
        public decimal ConsultationFee { get; set; }


    }
}
