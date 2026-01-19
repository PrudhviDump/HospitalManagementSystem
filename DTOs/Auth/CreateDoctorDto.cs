using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.DTOs.Auth
{
    public class CreateDoctorDto
    {
        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, MinLength(6)]
        public string Password { get; set; }

        [Required]
        public string Specialization { get; set; }
    }
}
