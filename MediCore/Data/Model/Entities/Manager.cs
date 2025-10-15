using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore.Data.Model.Entities
{
    public class Manager
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("AppUser")]
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(200)]
        public string Address { get; set; }

        public DateTime Dob { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }

        [MaxLength(50)]
        public string Phones { get; set; }

        // علاقات المدير بالموظفين
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
        public ICollection<Receptionist> Receptionists { get; set; } = new List<Receptionist>();
        public ICollection<It> ITStaff { get; set; } = new List<It>();
    }
}
