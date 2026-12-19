using NoCodeRequests.Domain.Enums;

namespace NoCodeRequests.Domain.Entities;

public class FormSubmission
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid FormDefinitionId { get; set; }
    public FormDefinition FormDefinition { get; set; } = null!;

    public Guid SubmittedByUserId { get; set; }
    public User SubmittedByUser { get; set; } = null!;

    public string DataJson { get; set; } = "{}";
    public SubmissionStatus Status { get; set; } = SubmissionStatus.Draft;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SubmittedAt { get; set; }

    public ICollection<SubmissionHistory> Histories { get; set; } = new List<SubmissionHistory>();
}