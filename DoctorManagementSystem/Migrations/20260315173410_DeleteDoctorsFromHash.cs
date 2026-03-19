using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DoctorManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class DeleteDoctorsFromHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 6);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "Id", "Description", "ImageUrl", "Name", "Specialization" },
                values: new object[,]
                {
                    { 1, "Experienced cardiologist specializing in heart diseases and cardiac treatments.", "/images/doctor1.jpg", "Dr. John Smith", "Cardiology" },
                    { 2, "Dermatologist specialized in skin diseases, acne treatment, and cosmetic dermatology.", "/images/doctor2.jpg", "Dr. Emily Johnson", "Dermatology" },
                    { 3, "Pediatrician with extensive experience in child healthcare and development.", "/images/doctor3.jpg", "Dr. Michael Brown", "Pediatrics" },
                    { 4, "Orthopedic surgeon specializing in bone and joint treatments.", "/images/doctor4.jpg", "Dr. Sarah Wilson", "Orthopedics" },
                    { 5, "Neurologist treating brain and nervous system disorders.", "/images/doctor5.jpg", "Dr. David Miller", "Neurology" },
                    { 6, "General physician providing primary healthcare services.", "/images/doctor6.jpg", "Dr. Olivia Taylor", "General Medicine" }
                });
        }
    }
}
