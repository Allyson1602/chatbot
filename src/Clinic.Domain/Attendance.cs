namespace Clinic.Domain;

public enum ConversationStatus { New, Active, WaitingForHuman, InHumanHandling, Closed }
public enum HandoffPriority { Normal, High, Emergency }
public enum AppointmentStatus { Requested, PendingApproval, Approved, Booking, Confirmed, Rejected, Cancelled, Expired, BookingFailed }
public enum ApprovalDecision { Approved, Rejected }

public sealed class Conversation
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public ConversationStatus Status { get; private set; } = ConversationStatus.New;
    public HandoffPriority Priority { get; private set; } = HandoffPriority.Normal;
    public Guid? AssignedUserId { get; private set; }
    public long Version { get; private set; }
    public void Activate() { Status = ConversationStatus.Active; Version++; }
    public void RequestHuman(HandoffPriority priority) { Priority = priority; Status = ConversationStatus.WaitingForHuman; Version++; }
    public void Claim(Guid userId)
    {
        if (Status is not (ConversationStatus.WaitingForHuman or ConversationStatus.Active)) throw new InvalidOperationException("A conversa não está disponível para atendimento humano.");
        AssignedUserId = userId; Status = ConversationStatus.InHumanHandling; Version++;
    }
    public void Close() { Status = ConversationStatus.Closed; Version++; }
}

public sealed class AppointmentRequest
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public bool IsProcedure { get; init; }
    public AppointmentStatus Status { get; private set; } = AppointmentStatus.Requested;
    public ProfessionalApproval? Approval { get; private set; }
    public void RequestApproval() => Status = IsProcedure ? AppointmentStatus.PendingApproval : AppointmentStatus.Approved;
    public void Approve(ProfessionalApproval approval)
    {
        if (!IsProcedure) throw new InvalidOperationException("Aprovação profissional só é necessária para procedimentos.");
        if (approval.Decision != ApprovalDecision.Approved) throw new InvalidOperationException("A aprovação não foi concedida.");
        Approval = approval; Status = AppointmentStatus.Approved;
    }
    public void BeginBooking()
    {
        if (IsProcedure && (Approval is null || Approval.IsExpired)) throw new InvalidOperationException("Procedimento exige aprovação profissional válida.");
        Status = AppointmentStatus.Booking;
    }
}

public sealed record ProfessionalApproval(Guid ProfessionalId, ApprovalDecision Decision, DateTimeOffset IssuedAt, DateTimeOffset? ExpiresAt)
{
    public bool IsExpired => ExpiresAt is not null && ExpiresAt <= DateTimeOffset.UtcNow;
}

public sealed record AuditEvent(string Action, string Resource, string Outcome, string CorrelationId, DateTimeOffset OccurredAt);
