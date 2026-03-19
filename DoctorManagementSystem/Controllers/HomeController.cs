using DoctorManagementSystem.Data;
using DoctorManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace DoctorManagementSystem.Controllers
{
    public class HomeController : Controller
    {

        // Displays the main home page
        public IActionResult Index()
        {
            return View();
        }


        // Displays the privacy page
        public IActionResult Privacy()
        {
            return View();
        }



        // GET:
       
        [HttpGet]
        public IActionResult CompleteAppointment(int doctorId, DateTime? selectedDate)
        {
            AppDbContext db = new AppDbContext();

            var allTimes = GenerateTimeSlots();

            List<TimeSpan> bookedTimes = new List<TimeSpan>();

            // only filter if date is selected
            if (selectedDate.HasValue)
            {
                bookedTimes = db.Appointments
                    .Where(a => a.DoctorId == doctorId &&
                                a.AppointmentDate.Date == selectedDate.Value.Date)
                    .Select(a => a.AppointmentTime)
                    .ToList();
            }

            var availableTimes = allTimes
                .Where(t => !bookedTimes.Contains(t))
                .ToList();

            ViewBag.Times = availableTimes;
            ViewBag.DoctorId = doctorId;
            ViewBag.SelectedDate = selectedDate;

            return View(availableTimes);
        }

        // Generates appointment time slots every 30 minutes between 9 AM and 6 PM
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


        [HttpGet]
        public IActionResult GetAvailableTimes(int doctorId, DateTime selectedDate)
        {
            AppDbContext db = new AppDbContext();

            var allTimes = GenerateTimeSlots();

            var bookedTimes = db.Appointments
                .Where(a => a.DoctorId == doctorId &&
                            a.AppointmentDate.Date == selectedDate.Date)
                .Select(a => a.AppointmentTime)
                .ToList();

            var availableTimes = allTimes
                .Where(t => !bookedTimes.Contains(t))
                .Select(t => t.ToString(@"hh\:mm"))
                .ToList();

            return Json(availableTimes);
        }
        // POST:
        [HttpPost]
        
        public IActionResult CompleteAppointment(Appointment model)
        {
            AppDbContext db = new AppDbContext();

            // block Friday & Saturday
            if (model.AppointmentDate.DayOfWeek == DayOfWeek.Friday ||
                model.AppointmentDate.DayOfWeek == DayOfWeek.Saturday)
            {
                TempData["ErrorMessage"] = "Appointments are not available on Friday or Saturday.";

                var bookedTimes = db.Appointments
                    .Where(a => a.DoctorId == model.DoctorId &&
                                a.AppointmentDate.Date == model.AppointmentDate.Date)
                    .Select(a => a.AppointmentTime)
                    .ToList();

                ViewBag.Times = GenerateTimeSlots()
                    .Where(t => !bookedTimes.Contains(t))
                    .ToList();

                ViewBag.DoctorId = model.DoctorId;

                return View(model);
            }

            // booked times for SAME DAY ONLY
            var bookedTimesToday = db.Appointments
                .Where(a => a.DoctorId == model.DoctorId &&
                            a.AppointmentDate.Date == model.AppointmentDate.Date)
                .Select(a => a.AppointmentTime)
                .ToList();

            // prevent duplicate booking
            if (bookedTimesToday.Contains(model.AppointmentTime))
            {
                TempData["ErrorMessage"] = "This time slot is already booked.";

                ViewBag.Times = GenerateTimeSlots()
                    .Where(t => !bookedTimesToday.Contains(t))
                    .ToList();

                ViewBag.DoctorId = model.DoctorId;

                return View(model);
            }

            // save patient
            Patient p = new Patient
            {
                Name = model.PatientName,
                Phone = model.Phone,
                Email = model.Email
            };

            db.Patients.Add(p);
            db.SaveChanges();

            // save appointment
            Appointment app = new Appointment
            {
                DoctorId = model.DoctorId,
                PatientId = p.Id,
                AppointmentDate = model.AppointmentDate,
                AppointmentTime = model.AppointmentTime
            };

            db.Appointments.Add(app);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Your appointment has been successfully completed.";

            return RedirectToAction("CompleteAppointment", new { doctorId = model.DoctorId });
        }

        // Displays a list of all reservations with doctor and patient information
        public IActionResult ReservationsManagement(string? q = null)
        {
            AppDbContext db = new AppDbContext();

            var reservations = db.Appointments
                .Join(db.Doctors,
                      a => a.DoctorId,
                      d => d.Id,
                      (a, d) => new
                      {
                          DoctorName = d.Name,
                          Date = a.AppointmentDate,
                          Time = a.AppointmentTime,
                          PatientId = a.PatientId
                      })
                .Join(db.Patients,
                      ad => ad.PatientId,
                      p => p.Id,
                      (ad, p) => new
                      {
                          Doctor = ad.DoctorName,
                          Patient = p.Name,
                          Date = ad.Date,
                          Time = ad.Time
                      })
                .ToList();

            if (q is not null)
            {
                reservations = reservations
                    .Where(r => r.Patient.ToLower().Contains(q))
                    .ToList();
            }

            ViewBag.PatientName = q;

            return View(reservations);
        }


        // Displays doctors and allows filtering by specialization
        public IActionResult BookAppointment(string specialization, int page = 1)
        {
            AppDbContext db = new AppDbContext();

            int pageSize = 3; 

            var doctorsQuery = db.Doctors.AsQueryable();

            // filter
            if (!string.IsNullOrEmpty(specialization) && specialization != "All")
            {
                doctorsQuery = doctorsQuery
                    .Where(d => d.Specialization == specialization);
            }

            // specializations dropdown
            ViewBag.Specializations = db.Doctors
                .Select(d => d.Specialization)
                .Distinct()
                .ToList();

            ViewBag.SelectedSpecialization = specialization;

            // pagination
            int totalDoctors = doctorsQuery.Count();

            var doctors = doctorsQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalDoctors / pageSize);

            return View(doctors);
        }


        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

    }
}