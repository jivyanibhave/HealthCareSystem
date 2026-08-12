using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthcareMVC.Models
{
    public class AppointmentVM
    {
        [Key]
        public int AppointmentId { get; set; }

        [ForeignKey("Patient")]
        public int PatientId { get; set; }

        public PatientVM? Patient { get; set; }

        [ForeignKey("Doctor")]
        public int DoctorId { get; set; }

        public DoctorVM? Doctor { get; set; }

        public DateTime AppointmentDate { get; set; }

        public TimeSpan AppointmentTime { get; set; }

        public string Status { get; set; } = "Pending";

        public string Reason { get; set; } = string.Empty;

        public string Remarks { get; set; } = string.Empty;

    }
}
