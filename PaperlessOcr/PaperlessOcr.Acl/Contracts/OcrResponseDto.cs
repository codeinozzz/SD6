namespace PaperlessOcr.Acl.Contracts;

public class OcrResponseDto
{
    public int document_id { get; set; }
    public string content { get; set; } = "";
    public string status { get; set; } = "success";
    public string? error { get; set; }
}