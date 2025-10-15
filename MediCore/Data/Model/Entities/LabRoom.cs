using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Data.Model.Entities
{
    public class LabRoom
    {
        [Key]
        public int No { get; set; }

        public string LabName { get; set; }
        public string Email { get; set; }


        [ForeignKey("Doctor")]
        public int? DoctorId { get; set; }
        public Doctor Doctor { get; set; }

        [ForeignKey("Patient")]
        public int? PatientId { get; set; }
        public Patient Patient { get; set; }

        [ForeignKey("It")]
        public int? ItId { get; set; }
        public It It { get; set; }

       

        public string Status { get; set; }  // مثل: "Waiting", "Processing", "Done"
        public DateTime CreatedAt { get; set; }
    }
}
