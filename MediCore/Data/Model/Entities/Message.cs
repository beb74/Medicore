namespace MediCore.Data.Model.Entities
{
    public class Message
    {
        public int Id { get; set; }
        public string SenderRole { get; set; } // "Manager" or "IT"
        public string ReceiverRole { get; set; } // "Manager" or "IT"
        public string Subject { get; set; }
        public string Body { get; set; }
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}
