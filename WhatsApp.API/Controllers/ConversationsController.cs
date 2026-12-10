using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhatsApp.Application.DTOs;
using WhatsApp.Application.Interfaces;
using WhatsApp.Domain.Enums;

namespace WhatsApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ConversationsController : ControllerBase
{
    private readonly IConversationService _conversationService;
    private readonly IMessageService _messageService;

    public ConversationsController(
        IConversationService conversationService,
        IMessageService messageService)
    {
        _conversationService = conversationService;
        _messageService = messageService;
    }

    [HttpGet]
    public async Task<IActionResult> GetConversations()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var isAdmin = User.IsInRole("Admin");

        var conversations = await _conversationService.GetConversationsForUserAsync(userId, isAdmin);
        return Ok(conversations);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetConversation(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var isAdmin = User.IsInRole("Admin");

        var conversation = await _conversationService.GetConversationByIdAsync(id, userId, isAdmin);

        if (conversation == null)
            return NotFound(new { message = "المحادثة غير موجودة أو ليس لديك صلاحية الوصول" });

        return Ok(conversation);
    }

    [HttpPost("{conversationId}/assign")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AssignConversation(int conversationId, [FromBody] AssignConversationDto assignDto)
    {
        var adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await _conversationService.AssignConversationAsync(conversationId, assignDto.AgentId, adminId);

        if (!result)
            return BadRequest(new { message = "فشل في تعيين المحادثة" });

        return Ok(new { message = "تم تعيين المحادثة بنجاح" });
    }

    [HttpPost("{conversationId}/send")]
    public async Task<IActionResult> SendMessage(int conversationId, [FromBody] SendMessageDto sendMessageDto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var isAdmin = User.IsInRole("Admin");

        try
        {
            var message = await _messageService.SendMessageAsync(conversationId, sendMessageDto, userId, isAdmin);

            if (message == null)
                return Forbid();

            return Ok(message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{conversationId}/messages/{messageId}/status")]
    public async Task<IActionResult> UpdateMessageStatus(int conversationId, int messageId, [FromBody] UpdateMessageStatusDto statusDto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var isAdmin = User.IsInRole("Admin");

        var conversation = await _conversationService.GetConversationByIdAsync(conversationId, userId, isAdmin);
        if (conversation == null)
            return NotFound(new { message = "المحادثة غير موجودة أو ليس لديك صلاحية الوصول" });

        if (!conversation.Messages.Any(m => m.Id == messageId))
            return NotFound(new { message = "الرسالة غير موجودة" });

        var result = await _messageService.UpdateMessageStatusAsync(messageId, statusDto.Status);
        if (!result)
            return BadRequest(new { message = "حالة الرسالة غير صالحة" });

        return Ok(new { message = "تم تحديث حالة الرسالة بنجاح" });
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto statusDto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var isAdmin = User.IsInRole("Admin");

        var result = await _conversationService.UpdateConversationStatusAsync(id, statusDto.Status, userId, isAdmin);

        if (!result)
            return BadRequest(new { message = "فشل في تحديث حالة المحادثة" });

        return Ok(new { message = "تم تحديث حالة المحادثة بنجاح" });
    }
}

public class UpdateStatusDto
{
    public ConversationStatus Status { get; set; }
}

public class UpdateMessageStatusDto
{
    public string Status { get; set; } = string.Empty;
}
