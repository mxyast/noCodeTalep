using NoCodeRequests.Application.DTOs.Forms;

namespace NoCodeRequests.Application.Interfaces;

public interface IFormDefinitionService
{
    Task<List<FormSummaryResponse>> GetAllAsync(bool isAdmin, CancellationToken ct = default);
    Task<FormDetailResponse> GetByIdAsync(Guid id, bool isAdmin, CancellationToken ct = default);
    Task<FormDetailResponse> CreateAsync(CreateFormRequest request, Guid adminUserId, CancellationToken ct = default);
    Task<FormDetailResponse> UpdateAsync(Guid id, UpdateFormRequest request, CancellationToken ct = default);
}