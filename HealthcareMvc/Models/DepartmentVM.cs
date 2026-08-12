using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace HealthcareMVC.Models
{
    public class DepartmentVM
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        public string DepartmentName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public ICollection<DoctorVM>? Doctors { get; set; }

    }
}
