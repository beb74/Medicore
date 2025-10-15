using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore.Data.Model.Entities
{
    public class Appointment
    {
        [Key]
        public int Id { get; set; }

        // تاريخ الموعد (اليوم)
        public DateTime Date { get; set; }        // تاريخ الموعد (بدون وقت)
        public string Time { get; set; }
        public string SpecializationRequested { get; set; }


        [ForeignKey("Patient")]
        public int? PatientId { get; set; }
        public Patient Patient { get; set; }

        [ForeignKey("Receptionist")]
        public int? ReceptionistId { get; set; }
        public Receptionist Receptionist { get; set; }

        [ForeignKey("Doctor")]
        public int? DoctorId { get; set; }
        public Doctor Doctor { get; set; }

        public string? Specialization { get; set; }

        public bool IsBooked { get; set; } = false;
        public string Status { get; set; } = "Pending";
    }
}
