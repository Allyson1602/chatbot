using Clinic.Application;
using Clinic.Domain;

namespace Clinic.Application.Tests;

public sealed class IntakeServiceTests
{
    [Fact]
    public void Webhook_repetido_reutiliza_a_mesma_conversa()
    {
        var store = new InMemoryConversationStore();
        var audit = new InMemoryAuditSink();
        var outbox = new InMemoryOutbox();
        var service = new IntakeService(store, audit, outbox);

        var first = service.Receive("provider-1", "+5511999999999", "Preciso de um profissional", "corr-1");
        var second = service.Receive("provider-1", "+5511999999999", "Preciso de um profissional", "corr-2");

        Assert.Equal(first.Id, second.Id);
        Assert.Equal(ConversationStatus.WaitingForHuman, second.Status);
        Assert.Equal(HandoffPriority.High, second.Priority);
    }
}
