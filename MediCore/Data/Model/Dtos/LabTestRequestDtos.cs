namespace MediCore.Data.Model.Dtos
{
    public class LabTestRequestDto
    {
        public int Id { get; set; }
        public string TestName { get; set; }
        public DateTime RequestedAt { get; set; }
        public string Status { get; set; }
        public string Result { get; set; }
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
        public int LabRoomId { get; set; }
    }
}