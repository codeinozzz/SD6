namespace PaperlessOcr.Api.Controllers;

using Microsoft.AspNetCore.Mvc;
using PaperlessOcr.Acl.Contracts;
using PaperlessOcr.Acl.Gateways;

[ApiController]
[Route("api/ocr")]
public class OcrController : ControllerBase
{
    private readonly OcrGateway _gateway;

    public OcrController()
    {
        _gateway = new OcrGateway();
    }

    [HttpPost("process")]
    public ActionResult<OcrResponseDto> Process([FromBody] OcrRequestDto request)
    {
        var response = _gateway.Process(request);
        return Ok(response);
    }
}
