using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore.Data.Model.Entities
{
    public class Room
    {
        [Key]
        public int Id { get; set; }
        // تغيير No إلى Id لتوحيد النمط
        public string RoomNumber { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Cost { get; set; }  // تكلفة الغرفة

        public bool IsAvailable { get; set; }  // هل الغرفة متاحة؟

        // ارتباط بـ Receptionist (اختياري)
        public int? ReceptionistId { get; set; }

        [ForeignKey("ReceptionistId")]
        public Receptionist Receptionist { get; set; }

        // ارتباط بـ Patient (اختياري)
        public int? PatientId { get; set; }

        [ForeignKey("PatientId")]
        public Patient Patient { get; set; }

        // ارتباط بـ IT (1:1)
        public It It { get; set; }
    }
}
