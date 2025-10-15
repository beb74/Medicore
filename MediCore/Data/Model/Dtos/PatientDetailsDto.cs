using MediCore.Data.Model.DTOs;

namespace MediCore.Data.Model.Dtos
{
    public class PatientDetailsDto
    {
        public int Id { get; set; }

        public string Email { get; set; }

        public string Ssn { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Gender { get; set; }
        public string Location { get; set; }
        public string? Specialization { get; set; }

        public RoomDto Room { get; set; }
        public List<LabRoomDto> LabRooms { get; set; }
        public List<XrayRoomDto> XrayRooms { get; set; }
    }

    public class RoomDto
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; }
        public string Type { get; set; }
    }


}
