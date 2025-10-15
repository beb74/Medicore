using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore.Data.Model.Entities
{
    public class Test
    {
        [Key]
        public int Id { get; set; }

        public string TestName { get; set; }

        public DateTime RequestedAt { get; set; } = DateTime.Now;

        public string? Result { get; set; }

        [ForeignKey("Doctor")]
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }

        [ForeignKey("Patient")]
        public int PatientId { get; set; }
        public Patient Patient { get; set; }
    }
}
