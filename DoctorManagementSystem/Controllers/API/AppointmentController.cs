using DoctorManagementSystem.Data;
using DoctorManagementSystem.DTOs;
using DoctorManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace DoctorManagementSystem.Controllers.API
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly AppDbContext _db;

        public AppointmentController(AppDbContext db)
        {
            _db = db;
        }

        // 🔹 Get Available Times
        [HttpGet("available-times")]
        public IActionResult GetAvailableTimes(int doctorId, DateTime date)
        {
            var allTimes = GenerateTimeSlots();

            var bookedTimes = _db.Appointments
                .Where(a => a.DoctorId == doctorId &&
                            a.AppointmentDate.Date == date.Date)
                .Select(a => a.AppointmentTime)
                .ToList();

            var available = allTimes
                .Where(t => !bookedTimes.Contains(t))
                .Select(t => t.ToString(@"hh\:mm"))
                .ToList();

            return Ok(available);
        }

        // 🔹 Book Appointment
        [HttpPost("book")]
        public IActionResult Book([FromBody] BookAppointmentDto dto)
        {
            if (dto.Date.DayOfWeek == DayOfWeek.Friday ||
                dto.Date.DayOfWeek == DayOfWeek.Saturday)
            {
                return BadRequest("Not allowed on weekends");
            }

            var bookedTimes = _db.Appointments
                .Where(a => a.DoctorId == dto.DoctorId &&
                            a.AppointmentDate.Date == dto.Date.Date)
                .Select(a => a.AppointmentTime)
                .ToList();

            if (bookedTimes.Contains(dto.Time))
                return BadRequest("Slot already booked");

            var patient = new Patient
            {
                Name = dto.PatientName,
                Phone = dto.Phone,
                Email = dto.Email
            };

            _db.Patients.Add(patient);
            _db.SaveChanges();

            var appointment = new Appointment
            {
                DoctorId = dto.DoctorId,
                PatientId = patient.Id,
                AppointmentDate = dto.Date,
                AppointmentTime = dto.Time
            };

            _db.Appointments.Add(appointment);
            _db.SaveChanges();

            return Ok(new { message = "Booked successfully" });
        }

        // 🔹 Get Doctors
        [HttpGet("doctors")]
        public IActionResult GetDoctors(string? specialization, int page = 1)
        {
            int pageSize = 3;

            var query = _db.Doctors.AsQueryable();

            if (!string.IsNullOrEmpty(specialization) && specialization != "All")
            {
                query = query.Where(d => d.Specialization == specialization);
            }

            var total = query.Count();

            var doctors = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Ok(new
            {
                total,
                page,
                data = doctors
            });
        }

        // 🔹 Time Slots
        private List<TimeSpan> GenerateTimeSlots()
        {
            List<TimeSpan> times = new List<TimeSpan>();

            TimeSpan start = new TimeSpan(9, 0, 0);
            TimeSpan end = new TimeSpan(18, 0, 0);

            while (start < end)
            {
                times.Add(start);
                start = start.Add(TimeSpan.FromMinutes(30));
            }

            return times;
        }
    }
}