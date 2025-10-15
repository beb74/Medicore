using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MediCore.Data.Model.Entities;

namespace MediCore.Data.Model.Requests
{
    public class XrayRequest
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public DateTime RequestedAt { get; set; }

        public string Status { get; set; }    // مثل: "Waiting", "InProgress", "Completed"
        public string Result { get; set; }    // نتيجة الأشعة إذا توفرت

        [ForeignKey("Doctor")]
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }

        [ForeignKey("Patient")]
        public int PatientId { get; set; }
        public Patient Patient { get; set; }


        [ForeignKey("XrayRoom")]
        public int XrayRoomId { get; set; }
        public XrayRoom XrayRoom { get; set; }

        [ForeignKey("Manager")]
        public int? ManagerId { get; set; }
        public Manager Manager { get; set; }
    }
}
