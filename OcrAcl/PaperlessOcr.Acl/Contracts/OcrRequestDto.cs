namespace PaperlessOcr.Acl.Contracts;

public class OcrRequestDto
{
    public int document_id { get; set; }
    public string file_path { get; set; } = "";
    public string mime_type { get; set; } = "";
    public string? lang { get; set; }
}