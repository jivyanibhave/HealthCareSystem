namespace HealthcareMVC.DTOs.Prescription
{
    public class CreatePrescriptionDto
    {
        public int AppointmentId { get; set; }

        public string MedicineName { get; set; } = string.Empty;

        public string Dosage { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;

        public string? Instructions { get; set; }

    }
}
