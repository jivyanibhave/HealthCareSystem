using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthcareMVC.Models
{
    public class PrescriptionVM
    {
        [Key]
        public int PrescriptionId { get; set; }

        [ForeignKey("Appointment")]
        public int AppointmentId { get; set; }

        public AppointmentVM? Appointment { get; set; }

        public string MedicineName { get; set; } = string.Empty;

        public string Dosage { get; set; } = string.Empty;

        public string Duration { get; set; } = string.Empty;

        public string Instructions { get; set; } = string.Empty;


    }
}
