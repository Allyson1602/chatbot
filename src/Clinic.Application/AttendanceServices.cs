using Clinic.Domain;

namespace Clinic.Application;

public interface IConversationStore
{
    Conversation GetOrCreate(string providerMessageId, string contact);
    Conversation? Get(Guid id);
    void Save(Conversation conversation);
}
public interface IAuditSink { void Append(AuditEvent auditEvent); }
public interface IWhatsAppVerifier { bool IsValid(string signature, string payload); }
public interface IOutbox { void Enqueue(string eventType, object payload, string correlationId); }

public sealed class IntakeService(IConversationStore conversations, IAuditSink audit, IOutbox outbox)
{
    public Conversation Receive(string providerMessageId, string contact, string text, string correlationId)
    {
        var conversation = conversations.GetOrCreate(providerMessageId, contact);
        conversation.Activate();
        var normalized = text.Trim();
        if (IsEmergency(normalized)) conversation.RequestHuman(HandoffPriority.Emergency);
        else if (IsHumanRequest(normalized)) conversation.RequestHuman(HandoffPriority.High);
        conversations.Save(conversation);
        outbox.Enqueue("conversation.message.received.v1", new { conversation.Id, Text = normalized }, correlationId);
        audit.Append(new AuditEvent("message.received", conversation.Id.ToString(), "accepted", correlationId, DateTimeOffset.UtcNow));
        return conversation;
    }
    private static bool IsEmergency(string text) => text.Contains("emergência", StringComparison.OrdinalIgnoreCase) || text.Contains("urgente", StringComparison.OrdinalIgnoreCase);
    private static bool IsHumanRequest(string text) => text.Contains("humano", StringComparison.OrdinalIgnoreCase) || text.Contains("profissional", StringComparison.OrdinalIgnoreCase);
}

public sealed class InMemoryConversationStore : IConversationStore
{
    private readonly Dictionary<string, Conversation> byProviderId = new(StringComparer.Ordinal);
    private readonly Dictionary<Guid, Conversation> byId = [];
    public Conversation GetOrCreate(string providerMessageId, string contact)
    {
        if (byProviderId.TryGetValue(providerMessageId, out var existing)) return existing;
        var conversation = new Conversation(); byProviderId[providerMessageId] = conversation; byId[conversation.Id] = conversation; return conversation;
    }
    public Conversation? Get(Guid id) => byId.GetValueOrDefault(id);
    public void Save(Conversation conversation) => byId[conversation.Id] = conversation;
}
public sealed class InMemoryAuditSink : IAuditSink
{
    public List<AuditEvent> Events { get; } = [];
    public void Append(AuditEvent auditEvent) => Events.Add(auditEvent);
}
public sealed class InMemoryOutbox : IOutbox
{
    public List<(string Type, object Payload, string CorrelationId)> Messages { get; } = [];
    public void Enqueue(string eventType, object payload, string correlationId) => Messages.Add((eventType, payload, correlationId));
}
