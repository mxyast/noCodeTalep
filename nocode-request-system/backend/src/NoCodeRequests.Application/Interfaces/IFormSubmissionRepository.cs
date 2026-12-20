using NoCodeRequests.Domain.Entities;

namespace NoCodeRequests.Application.Interfaces;

public interface IFormSubmissionRepository
{
    Task<FormSubmission?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(FormSubmission submission, CancellationToken ct = default);
    Task AddHistoryAsync(SubmissionHistory history, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}