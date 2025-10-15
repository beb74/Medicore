using System;

namespace MediCore.Data.Model.Dtos
{
    public class AppointmentDto
    {
        public int AppointmentId { get; set; }
        public DateTime Date { get; set; }
        public string Time { get; set; }
        public int ReceptionistId { get; set; }


    }
}
