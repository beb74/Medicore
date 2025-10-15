using MediCore.Data.Model.Requests;

public class Result
{
    public int Id { get; set; }
    public string? Value { get; set; }
    public DateTime Date { get; set; }

    public int? LabTestRequestId { get; set; }
    public LabTestRequest? LabTestRequest { get; set; }

    public int? XrayRequestId { get; set; }
    public XrayRequest? XrayRequest { get; set; }
}