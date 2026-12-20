using NoCodeRequests.Application.DTOs.Submissions;

namespace NoCodeRequests.Application.Interfaces;

public interface ISubmissionService
{
    Task<SubmissionDetailResponse> GetByIdAsync(Guid id, Guid currentUserId, string currentUserRole, CancellationToken ct = default);
    Task<SubmissionDetailResponse> CreateAsync(CreateSubmissionRequest request, Guid currentUserId, CancellationToken ct = default);
    Task<SubmissionDetailResponse> UpdateDraftAsync(Guid id, UpdateSubmissionRequest request, Guid currentUserId, CancellationToken ct = default);
    Task<SubmissionDetailResponse> SubmitAsync(Guid id, Guid currentUserId, CancellationToken ct = default);
}