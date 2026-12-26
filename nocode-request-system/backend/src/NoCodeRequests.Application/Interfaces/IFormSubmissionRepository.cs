using NoCodeRequests.Domain.Entities;
using NoCodeRequests.Domain.Enums;

namespace NoCodeRequests.Application.Interfaces;

public interface IFormSubmissionRepository
{
    Task<FormSubmission?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(FormSubmission submission, CancellationToken ct = default);
    Task AddHistoryAsync(SubmissionHistory history, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
    Task<List<FormSubmission>> GetFilteredAsync(Guid? submittedByUserId,bool excludeDrafts,Guid? formDefinitionId,SubmissionStatus? status,CancellationToken ct = default);
}