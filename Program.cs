using DoctorManagementSystem.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;
using DoctorManagementSystem.Models;

namespace DoctorManagementSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            // 🔹 CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            // 🔹 Database
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase("DoctorDb"));

            // 🔹 Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // 🔹 JWT
            var jwtSettings = builder.Configuration.GetSection("Jwt");

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = jwtSettings["Issuer"],
                    ValidAudience = jwtSettings["Audience"],

                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings["Key"])
                    )
                };
            });



            var app = builder.Build();

            

            app.UseCors("AllowAll");
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSwagger();
            app.UseSwaggerUI();
            app.MapControllers();

            // 🔹 Seed Data
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.EnsureCreated();

                if (!db.Doctors.Any())
                {
                    db.Doctors.AddRange(
                        new Doctor { Name = "د. أحمد خليل", Specialization = "طبيب قلب", Description = "خبير في أمراض القلب والأوعية الدموية.", IsAvailable = true, ImageUrl = "images/doctor1.jpg" },
                        new Doctor { Name = "د. سارة منصور", Specialization = "طبيبة جلدية", Description = "أخصائية في العناية بالبشرة والأمراض الجلدية.", IsAvailable = true, ImageUrl = "images/doctor2.jpg" },
                        new Doctor { Name = "د. عمر عبد الله", Specialization = "طبيب أعصاب", Description = "خبير في الدماغ والأعصاب.", IsAvailable = true, ImageUrl = "images/doctor3.jpg" },
                        new Doctor { Name = "د. ليلى حسن", Specialization = "طبيبة أطفال", Description = "طبيبة متخصصة في صحة الأطفال.", IsAvailable = true, ImageUrl = "images/doctor4.jpg" }
                    );
                    db.SaveChanges();
                }

                if (!db.Patients.Any())
                {
                    db.Patients.AddRange(
                        new Patient { Name = "محمد يوسف", Phone = "0501234567", Email = "mohammed@example.com", CreatedAt = DateTime.Now },
                        new Patient { Name = "فاطمة علي", Phone = "0507654321", Email = "fatima@example.com", CreatedAt = DateTime.Now }
                    );
                    db.SaveChanges();
                }

                if (!db.Appointments.Any())
                {
                    var doctor1 = db.Doctors.First();
                    var patient1 = db.Patients.First();

                    db.Appointments.AddRange(
                        new Appointment { 
                            PatientName = patient1.Name, 
                            Phone = patient1.Phone, 
                            Email = patient1.Email, 
                            AppointmentDate = DateTime.Now.AddDays(1), 
                            AppointmentTime = new TimeSpan(10, 0, 0), 
                            PatientId = patient1.Id, 
                            DoctorId = doctor1.Id 
                        },
                        new Appointment { 
                            PatientName = "خالد سعيد", 
                            Phone = "0509998888", 
                            Email = "khaled@example.com", 
                            AppointmentDate = DateTime.Now.AddDays(2), 
                            AppointmentTime = new TimeSpan(14, 30, 0), 
                            PatientId = 0,
                            DoctorId = doctor1.Id 
                        }
                    );
                    db.SaveChanges();
                }
            }

            app.Run();
        }
    }
}