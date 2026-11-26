using Clinic.Application;
using Clinic.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Api.Controllers;

[ApiController]
[Route("api/v1")]
public sealed class AttendanceController(IntakeService intake, IConversationStore conversations, IWhatsAppVerifier verifier) : ControllerBase
{
    [HttpPost("webhooks/whatsapp")]
    public ActionResult<WebhookAcceptedResponse> ReceiveWhatsApp(WhatsAppWebhookRequest request)
    {
        if (!verifier.IsValid(request.Signature, request.Text)) return Unauthorized();
        var conversation = intake.Receive(request.ProviderMessageId, request.From, request.Text, request.CorrelationId);
        return Accepted(new WebhookAcceptedResponse(conversation.Id.ToString(), request.CorrelationId, "accepted"));
    }

    [HttpGet("conversations/{id:guid}")]
    public ActionResult<ConversationResponse> GetConversation(Guid id)
    {
        var conversation = conversations.Get(id);
        return conversation is null ? NotFound() : Ok(ToResponse(conversation));
    }

    [HttpPost("conversations/{id:guid}/claim")]
    public ActionResult<ConversationResponse> Claim(Guid id, ClaimConversationRequest request)
    {
        var conversation = conversations.Get(id);
        if (conversation is null) return NotFound();
        conversation.Claim(request.UserId);
        conversations.Save(conversation);
        return Ok(ToResponse(conversation));
    }

    private static ConversationResponse ToResponse(Clinic.Domain.Conversation conversation) =>
        new(conversation.Id, conversation.Status.ToString(), conversation.Priority.ToString(), conversation.AssignedUserId, conversation.Version);
}
