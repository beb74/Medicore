using System.ComponentModel.DataAnnotations;

namespace MediCore.Data.Model.Dtos
{
    public class RegisterDto
    {
        // Identity fields
        [Required]
        public string FullName { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; } // "Patient", "Doctor", "Receptionist"

        // Common fields
        public string Gender { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }

        // Patient-specific
        public DateTime? DateOfBirth { get; set; }

        // Doctor-specific
        public string Specialization { get; set; }

        // Receptionist-specific
        public string ShiftTime { get; set; }
    }

}
