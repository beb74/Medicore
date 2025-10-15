public class ResultDto
{
    public string? Value { get; set; }
    public DateTime Date { get; set; }

    // لتحديد مصدر النتيجة (تحليل أو أشعة)
    public int? LabTestRequestId { get; set; }
    public int? XrayRequestId { get; set; }
}