namespace HealthcareMVC.DTOs.Patient
{
    public class UpdatePatientDto
    {
        public int PatientId { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

    }
}
