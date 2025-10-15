using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore.Data.Model.Entities
{
    public class It
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("AppUser")]
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }

        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public string ContactInfo { get; set; }

        [ForeignKey("Manager")]
        public int? ManagerId { get; set; }
        public Manager Manager { get; set; }

        [ForeignKey("Room")]
        public int? RoomId { get; set; }
        public Room Room { get; set; }

        [ForeignKey("LabRoom")]
        public int? LabRoomId { get; set; }
        public LabRoom LabRoom { get; set; }

        [ForeignKey("XrayRoom")]
        public int? XrayRoomId { get; set; }
        public XrayRoom XrayRoom { get; set; }
    }
}


