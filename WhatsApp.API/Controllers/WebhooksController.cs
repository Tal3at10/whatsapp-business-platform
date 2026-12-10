using Microsoft.AspNetCore.Mvc;
using WhatsApp.Application.DTOs;
using WhatsApp.Application.Interfaces;

namespace WhatsApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WebhooksController : ControllerBase
{
    private readonly IWebhookService _webhookService;

    public WebhooksController(IWebhookService webhookService)
    {
        _webhookService = webhookService;
    }

    [HttpPost("messages")]
    public async Task<IActionResult> ReceiveMessage([FromBody] IncomingWebhookRequest request)
    {
        var messageDto = request.ToDto();

        if (string.IsNullOrWhiteSpace(messageDto.MessageId))
            ModelState.AddModelError(nameof(messageDto.MessageId), "The MessageId field is required.");
        if (string.IsNullOrWhiteSpace(messageDto.From))
            ModelState.AddModelError(nameof(messageDto.From), "The From field is required.");
        if (messageDto.Timestamp == default)
            ModelState.AddModelError(nameof(messageDto.Timestamp), "The Timestamp field is required.");
        if (string.IsNullOrWhiteSpace(messageDto.Type))
            ModelState.AddModelError(nameof(messageDto.Type), "The Type field is required.");
        if (string.IsNullOrWhiteSpace(messageDto.Message))
            ModelState.AddModelError(nameof(messageDto.Message), "The Message field is required.");

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _webhookService.ProcessIncomingMessageAsync(messageDto);

        if (!result)
            return Ok(new { message = "رسالة مكررة، تم تجاهلها" });

        return Ok(new { message = "تم استلام الرسالة بنجاح" });
    }
}
