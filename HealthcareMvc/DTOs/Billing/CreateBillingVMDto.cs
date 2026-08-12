using System.ComponentModel.DataAnnotations;

namespace HealthcareMVC.DTOs.Billing
{
    public class CreateBillingVMDto
    {
        [Required(ErrorMessage = "Patient is required")]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Appointment is required")]
        public int AppointmentId { get; set; }

        [Required(ErrorMessage = "Consultation Fee is required")]
        [Range(0, double.MaxValue)]
        public decimal ConsultationFee { get; set; }

        [Required(ErrorMessage = "Medicine Fee is required")]
        [Range(0, double.MaxValue)]
        public decimal MedicineFee { get; set; }

        [Required(ErrorMessage = "Lab Fee is required")]
        [Range(0, double.MaxValue)]
        public decimal LabFee { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Discount { get; set; }

        [Range(0, double.MaxValue)]
        public decimal GST { get; set; }

        public decimal TotalAmount { get; set; }

        [Required]
        public string PaymentStatus { get; set; } = "Pending";
    }
}