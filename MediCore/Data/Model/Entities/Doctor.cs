using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MediCore.Data.Model.Requests;

namespace MediCore.Data.Model.Entities
{
    public class Doctor
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("AppUser")]
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }
        public string Name { get; set; }

        public string Address { get; set; }

        public string Gender { get; set; }

        public DateTime Dob { get; set; }

        public decimal Salary { get; set; }

        public string Phones { get; set; }

        public string Specialization { get; set; }

        [ForeignKey("Manager")]
        public int? ManagerId { get; set; }

        public Manager Manager { get; set; }

        public ICollection<Patient> Patients { get; set; }
        public ICollection<XrayRequest> XrayRequests { get; set; }
        public ICollection<LabTestRequest> LabTestRequests { get; set; }
        public ICollection<LabRoom> LabRooms { get; set; }
        public ICollection<XrayRoom> XrayRooms { get; set; }
        public List<Prescription> Prescriptions { get; set; }


    }
}
