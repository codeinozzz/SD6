namespace PaperlessOcr.Acl.Translators;

using PaperlessOcr.Acl.Contracts;

public class OcrTranslator
{
    public OcrResponseDto ToResponse(int documentId, string extractedText)
    {
        return new OcrResponseDto
        {
            document_id = documentId,
            content = extractedText,
            status = "success"
        };
    }

    public OcrResponseDto ToErrorResponse(int documentId, string errorMessage)
    {
        return new OcrResponseDto
        {
            document_id = documentId,
            content = "",
            status = "failed",
            error = errorMessage
        };
    }
}