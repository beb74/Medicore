using MediCore.Data.Model.Entities;
using MediCore.Data.Model.Requests;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

public class Patient
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("AppUser")]
    public string AppUserId { get; set; }
    public AppUser AppUser { get; set; }

    public string? Ssn { get; set; }

    // يمكن الإبقاء عليه كوسيلة تواصل مع المريض
    public string Email { get; set; }

    public string Name { get; set; }

    public string Phone { get; set; }

    public string Gender { get; set; }

    public string Location { get; set; }

    public string Specialization { get; set; }

    // علاقة الغرفة إن وجدت
    public int? RoomNo { get; set; }
    public Room Room { get; set; }

    // طلبات الأشعة والتحاليل التي قدمها المريض
    public ICollection<XrayRequest> XrayRequests { get; set; }
    public ICollection<LabTestRequest> LabTestRequests { get; set; }

    // المواعيد والوصفات الطبية
    public ICollection<Appointment> Appointments { get; set; }
    public ICollection<Prescription> Prescriptions { get; set; }

    // روابط لغرف التحاليل والأشعة (ممكن لإدارة الطلبات أو ملاحظات)
    public ICollection<LabRoom> LabRooms { get; set; }
    public ICollection<XrayRoom> XrayRooms { get; set; }

    public ICollection<MedicalRecord> MedicalRecords { get; set; }
    public ICollection<Diagnosis> Diagnoses { get; set; }
    public ICollection<Test> Tests { get; set; }
}
