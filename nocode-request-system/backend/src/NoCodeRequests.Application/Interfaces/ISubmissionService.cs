using NoCodeRequests.Application.DTOs.Submissions;

namespace NoCodeRequests.Application.Interfaces;

public interface ISubmissionService
{
    Task<SubmissionDetailResponse> GetByIdAsync(Guid id, Guid currentUserId, string currentUserRole, CancellationToken ct = default);
    Task<SubmissionDetailResponse> CreateAsync(CreateSubmissionRequest request, Guid currentUserId, CancellationToken ct = default);
    Task<SubmissionDetailResponse> UpdateDraftAsync(Guid id, UpdateSubmissionRequest request, Guid currentUserId, CancellationToken ct = default);
    Task<SubmissionDetailResponse> SubmitAsync(Guid id, Guid currentUserId, CancellationToken ct = default);
    Task<List<SubmissionListItemResponse>> GetListAsync(SubmissionFilterQuery filter,Guid currentUserId,string currentUserRole,CancellationToken ct = default);
    Task<SubmissionDetailResponse> ApproveAsync(Guid id,ApprovalDecisionRequest request,Guid managerUserId,CancellationToken ct = default);
    Task<SubmissionDetailResponse> RejectAsync(Guid id,ApprovalDecisionRequest request,Guid managerUserId,CancellationToken ct = default);
}