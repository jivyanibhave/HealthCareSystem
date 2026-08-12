using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthcareMVC.Models
{
    public class BillingVM
    {
        [Key]
        public int BillId { get; set; }

        [ForeignKey("Patient")]
        public int PatientId { get; set; }

        public PatientVM? Patient { get; set; }

        [ForeignKey("Appointment")]
        public int AppointmentId { get; set; }

        public AppointmentVM? Appointment { get; set; }

        public decimal ConsultationFee { get; set; }

        public decimal MedicineFee { get; set; }

        public decimal LabFee { get; set; }

        public decimal Discount { get; set; }

        public decimal GST { get; set; }

        public decimal TotalAmount { get; set; }
        public string PaymentStatus { get; set; } = "Pending";


    }
}
