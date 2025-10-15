namespace MediCore.Data.Model.Dtos
{
    public class XrayRequestDto
    {
        public string Name { get; set; }
        public string Status { get; set; }
        public string Result { get; set; }
        public int DoctorId { get; set; }
        public int XrayRoomId {get; set; }
        public int PatientId { get; set; }
        public int? ManagerId { get; set; }
    }
}