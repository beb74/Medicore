using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MediCore.Data.Model.Entities;

namespace MediCore.Data.Model.Requests
{
    public class LabTestRequest
    {
        [Key]
        public int Id { get; set; }

        public DateTime RequestedAt { get; set; }
        public string Status { get; set; }
        public string Result { get; set; }
        public string TestName { get; set; }

        [ForeignKey("Doctor")]
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }  // Navigation property

        [ForeignKey("Patient")]
        public int PatientId { get; set; }
        public Patient Patient { get; set; }  // Navigation property

        [ForeignKey("LabRoom")]
        public int LabRoomId { get; set; }
        public LabRoom LabRoom { get; set; }  // Navigation property
    }
}
