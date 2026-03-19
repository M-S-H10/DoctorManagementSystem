using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoctorManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class empty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
INSERT INTO Doctors (Name, Specialization, ImageUrl, Description)
VALUES
('Dr. John Smith', 'Cardiology', '/images/doctor1.jpg', 'Experienced cardiologist specializing in heart diseases and cardiac treatments.'),
('Dr. Emily Johnson', 'Dermatology', '/images/doctor2.jpg', 'Dermatologist specialized in skin diseases, acne treatment, and cosmetic dermatology.'),
('Dr. Michael Brown', 'Pediatrics', '/images/doctor3.jpg', 'Pediatrician with extensive experience in child healthcare and development.'),
('Dr. Sarah Wilson', 'Orthopedics', '/images/doctor4.jpg', 'Orthopedic surgeon specializing in bone and joint treatments.'),
('Dr. David Miller', 'Neurology', '/images/doctor5.jpg', 'Neurologist treating brain and nervous system disorders.'),
('Dr. Olivia Taylor', 'General Medicine', '/images/doctor6.jpg', 'General physician providing primary healthcare services.');
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE Doctors");
        }

    }
}
