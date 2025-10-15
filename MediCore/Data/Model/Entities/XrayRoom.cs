using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore.Data.Model.Entities
{
    public class XrayRoom
    {
        [Key]
        public int No { get; set; }
        public string XrayType { get; set; }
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
    }
}
