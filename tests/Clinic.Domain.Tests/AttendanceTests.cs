using Clinic.Domain;

namespace Clinic.Domain.Tests;

public sealed class AttendanceTests
{
    [Fact]
    public void Procedimento_nao_pode_iniciar_agendamento_sem_aprovacao()
    {
        var request = new AppointmentRequest { IsProcedure = true };
        request.RequestApproval();
        Assert.Throws<InvalidOperationException>(() => request.BeginBooking());
    }

    [Fact]
    public void Profissional_pode_aprovar_procedimento_e_iniciar_agendamento()
    {
        var request = new AppointmentRequest { IsProcedure = true };
        request.RequestApproval();
        request.Approve(new ProfessionalApproval(Guid.NewGuid(), ApprovalDecision.Approved, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddHours(1)));
        request.BeginBooking();
        Assert.Equal(AppointmentStatus.Booking, request.Status);
    }

    [Fact]
    public void Conversa_de_emergencia_fica_aguardando_atendimento_humano()
    {
        var conversation = new Conversation();
        conversation.Activate();
        conversation.RequestHuman(HandoffPriority.Emergency);
        Assert.Equal(ConversationStatus.WaitingForHuman, conversation.Status);
        Assert.Equal(HandoffPriority.Emergency, conversation.Priority);
    }
}
