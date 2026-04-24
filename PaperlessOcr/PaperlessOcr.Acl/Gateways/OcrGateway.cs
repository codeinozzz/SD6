namespace PaperlessOcr.Acl.Gateways;

using PaperlessOcr.Acl.Contracts;
using PaperlessOcr.Acl.Translators;

public class OcrGateway
{
    private readonly OcrTranslator _translator;

    public OcrGateway()
    {
        _translator = new OcrTranslator();
    }

    public OcrResponseDto Process(OcrRequestDto request)
    {
        if (!File.Exists(request.file_path))
            return _translator.ToErrorResponse(
                request.document_id,
                $"Archivo no encontrado: {request.file_path}"
            );

        var fileInfo = new FileInfo(request.file_path);
        var fakeText = $"Archivo recibido: {fileInfo.Name}, tamaño: {fileInfo.Length} bytes, tipo: {request.mime_type}";

        return _translator.ToResponse(request.document_id, fakeText);
    }
}