namespace MediCore.Data.Model.Dtos
{
    public class RoomDtos
    {
        public string RoomNumber { get; set; }
        public decimal Cost { get; set; }
        public bool IsAvailable { get; set; }
        public int? ReceptionistId { get; set; }
        public int? PatientId { get; set; }
    }
}
