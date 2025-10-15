namespace MediCore.Data.Model.Requests
{
    public class ReportRequest
    {
        public int ManagerId { get; set; }
        public string ReportContent { get; set; }
        public DateTime ReportDate { get; set; } = DateTime.Now;
    }
}
