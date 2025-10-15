using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Data.Model.Entities
{
    public class Receptionist
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("AppUser")]
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }


        public string Name { get; set; }
        public string Phones { get; set; }

        [ForeignKey("Manager")]
        public int? ManagerId { get; set; }

        public Manager Manager { get; set; }

        public ICollection<Patient> Patients { get; set; }
        public ICollection<Room> Rooms { get; set; }
        public ICollection<Appointment> Appointments { get; set; }

    }
}
