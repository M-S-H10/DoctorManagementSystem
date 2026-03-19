using System.ComponentModel.DataAnnotations;

namespace DoctorManagementSystem.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required]
        public string PatientName { get; set; } = string.Empty;
        [Required]
        public string Phone { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public DateTime AppointmentDate { get; set; }

        public TimeSpan AppointmentTime { get; set; }
        public int PatientId { get; set; }

        public int DoctorId { get; set; }
    }
}
