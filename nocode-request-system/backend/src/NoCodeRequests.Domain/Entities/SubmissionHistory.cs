using NoCodeRequests.Domain.Enums;

namespace NoCodeRequests.Domain.Entities;

public class SubmissionHistory
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid FormSubmissionId { get; set; }
    public FormSubmission FormSubmission { get; set; } = null!;

    public Guid ActorUserId { get; set; }
    public User ActorUser { get; set; } = null!;

    public WorkflowAction Action { get; set; }
    public SubmissionStatus? FromStatus { get; set; }
    public SubmissionStatus ToStatus { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}