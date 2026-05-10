using Microsoft.EntityFrameworkCore;

namespace DoctorManagementSystem.Models
{
    public class Doctor
    {
       
        public int Id { get; set; }

        public string Name { get; set; }=string.Empty;

        public string Specialization { get; set; }=string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public bool IsAvailable { get; set; }


        public string Description { get; set; } = string.Empty;



        
    }
}
