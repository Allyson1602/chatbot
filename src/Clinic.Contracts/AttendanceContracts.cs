namespace Clinic.Contracts;

public sealed record WhatsAppWebhookRequest(string ProviderMessageId, string From, string Text, string Signature, string CorrelationId);
public sealed record WebhookAcceptedResponse(string MessageId, string CorrelationId, string Status);
public sealed record ClaimConversationRequest(Guid UserId);
public sealed record ConversationResponse(Guid Id, string Status, string Priority, Guid? AssignedUserId, long Version);

public static class RolePermissions
{
    public static readonly IReadOnlyDictionary<string, string[]> Defaults = new Dictionary<string, string[]>
    {
        ["administrator"] = ["users.manage", "roles.manage", "settings.manage", "integrations.manage"],
        ["receptionist"] = ["conversations.manage", "scheduling.manage"],
        ["clinician"] = ["clinical.read", "triage.perform", "procedures.approve", "conversations.manage"],
        ["auditor"] = ["audit.read"]
    };
}
