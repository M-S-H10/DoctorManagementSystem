namespace DoctorManagementSystem.DTOs
{
    public class BookAppointmentDto
    {
        public int DoctorId { get; set; }

        public string PatientName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
    }
}
