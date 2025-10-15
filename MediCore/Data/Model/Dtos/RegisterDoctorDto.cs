using System.ComponentModel.DataAnnotations;

namespace MediCore.Data.Model.Dtos
{
    public class RegisterDoctorDto
    {
        [Required]
        public string UserName { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string Specialization { get; set; }

        // الحقول الإضافية التي تتطلب تعبئة في Doctor
        public string Address { get; set; }
        public string Gender { get; set; }
        public DateTime? Dob { get; set; }
        public decimal? Salary { get; set; }
        public string Phones { get; set; }
    }
}
