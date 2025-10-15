namespace MediCore.Data.Model.DTOs
{
    public class PrescriptionDto
    {
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public string PatientEmail { get; set; }  // الايميل للتأكيد والإرسال

        public string MedicationName { get; set; }
        public string Dosage { get; set; }
        public string Instructions { get; set; }
        
        
    }
}