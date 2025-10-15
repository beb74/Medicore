using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore.Data.Model.Entities
{
    public class MedicalRecord
    {
        [Key]
        public int Id { get; set; }

        public string Diagnosis { get; set; }  // Diagnosis field
        public string Treatment { get; set; }  // Treatment field
        public string Notes { get; set; }  // Notes for additional information

        public DateTime CreatedAt { get; set; } = DateTime.Now;  // Timestamp of when the record is created

        // Foreign key to link the MedicalRecord to a Patient via PatientSsn
        [ForeignKey("Patient")]
        
        public int PatientId { get; set; }
        public Patient Patient { get; set; }
        // Add PatientSsn as a foreign key

        // Navigation property to access the related Patient entity
        


    }
}
