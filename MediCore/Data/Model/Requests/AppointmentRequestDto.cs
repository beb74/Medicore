using System;

namespace MediCore.Data.Model.Requests
{
    public class AppointmentRequestDto
    {
        public int PatientId { get; set; }
        public int DoctorId { get; set; }  // أو تخصص فقط لو بدك تخصص
        public int ReceptionistId { get; set; }

        public string SpecializationRequested { get; set; }
        public string Notes { get; set; }  // أي ملاحظات إضافية
        public DateTime Date { get; set; }
        public string Time { get; set; }
    }
}
