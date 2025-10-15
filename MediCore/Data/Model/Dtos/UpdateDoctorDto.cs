using System;

namespace MediCore.Data.Model.DTOs
{
    public class UpdateDoctorDto
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string Gender { get; set; }
        public DateTime? Dob { get; set; } // يمكن أن يكون null
        public decimal? Salary { get; set; } // يمكن أن يكون null
        public string Phones { get; set; }
        public string Specialization { get; set; }
        public int? ManagerId { get; set; } // يمكن أن يكون null في حال لم يكن هناك تغيير
    }
}