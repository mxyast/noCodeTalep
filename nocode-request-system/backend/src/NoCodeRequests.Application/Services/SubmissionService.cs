using System.Text.Json;
using NoCodeRequests.Application.DTOs.Forms;
using NoCodeRequests.Application.DTOs.Submissions;
using NoCodeRequests.Application.Exceptions;
using NoCodeRequests.Application.Interfaces;
using NoCodeRequests.Domain.Entities;
using NoCodeRequests.Domain.Enums;
using NoCodeRequests.Domain.Workflow;

namespace NoCodeRequests.Application.Services;

public class SubmissionService(
    IFormSubmissionRepository submissionRepository,
    IFormDefinitionRepository formRepository,
    IDynamicFormValidator validator) : ISubmissionService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public async Task<SubmissionDetailResponse> GetByIdAsync(
        Guid id,
        Guid currentUserId,
        string currentUserRole,
        CancellationToken ct = default)
    {
        var submission = await submissionRepository.GetByIdWithDetailsAsync(id, ct)
            ?? throw new KeyNotFoundException("Talep bulunamadı.");

        if (currentUserRole == nameof(UserRole.Employee) && submission.SubmittedByUserId != currentUserId)
            throw new ForbiddenAccessException("Başka bir çalışanın talebini görüntüleyemezsiniz.");

        if (currentUserRole == nameof(UserRole.Manager) && submission.Status == SubmissionStatus.Draft)
            throw new ForbiddenAccessException("Yöneticiler taslak durumundaki talepleri görüntüleyemez.");

        return ToDetailResponse(submission);
    }

    public async Task<SubmissionDetailResponse> CreateAsync(
        CreateSubmissionRequest request,
        Guid currentUserId,
        CancellationToken ct = default)
    {
        var form = await formRepository.GetByIdAsync(request.FormDefinitionId, ct);
        if (form is null || !form.IsActive)
            throw new KeyNotFoundException("Aktif form tanımı bulunamadı.");

        var fields = DeserializeFields(form.SchemaJson);
        var errors = validator.Validate(fields, request.Data, enforceRequired: !request.SaveAsDraft);
        if (errors.Count > 0)
            throw new ArgumentException(string.Join(" ", errors));

        var now = DateTime.UtcNow;
        var initialStatus = request.SaveAsDraft ? SubmissionStatus.Draft : SubmissionStatus.PendingApproval;

        var submission = new FormSubmission
        {
            FormDefinitionId = form.Id,
            SubmittedByUserId = currentUserId,
            DataJson = request.Data.GetRawText(),
            Status = initialStatus,
            CreatedAt = now,
            UpdatedAt = now,
            SubmittedAt = request.SaveAsDraft ? null : now
        };

        var history = new SubmissionHistory
        {
            FormSubmissionId = submission.Id,
            ActorUserId = currentUserId,
            Action = request.SaveAsDraft ? WorkflowAction.Created : WorkflowAction.Submitted,
            FromStatus = null,
            ToStatus = initialStatus,
            Comment = request.SaveAsDraft ? "Taslak oluşturuldu." : "Talep oluşturuldu ve onaya gönderildi.",
            CreatedAt = now
        };

        await submissionRepository.AddAsync(submission, ct);
        await submissionRepository.AddHistoryAsync(history, ct);
        await submissionRepository.SaveChangesAsync(ct);

        var saved = await submissionRepository.GetByIdWithDetailsAsync(submission.Id, ct)
            ?? throw new InvalidOperationException("Kayıt oluşturulduktan sonra yüklenemedi.");

        return ToDetailResponse(saved);
    }

    public async Task<SubmissionDetailResponse> UpdateDraftAsync(
        Guid id,
        UpdateSubmissionRequest request,
        Guid currentUserId,
        CancellationToken ct = default)
    {
        var submission = await submissionRepository.GetByIdWithDetailsAsync(id, ct)
            ?? throw new KeyNotFoundException("Talep bulunamadı.");

        if (submission.SubmittedByUserId != currentUserId)
            throw new ForbiddenAccessException("Sadece kendi taslağınızı güncelleyebilirsiniz.");

        if (submission.Status != SubmissionStatus.Draft)
            throw new InvalidOperationException("Yalnızca Taslak durumundaki talepler düzenlenebilir.");

        var fields = DeserializeFields(submission.FormDefinition.SchemaJson);
        var errors = validator.Validate(fields, request.Data, enforceRequired: false);
        if (errors.Count > 0)
            throw new ArgumentException(string.Join(" ", errors));

        var now = DateTime.UtcNow;
        submission.DataJson = request.Data.GetRawText();
        submission.UpdatedAt = now;

        await submissionRepository.AddHistoryAsync(new SubmissionHistory
        {
            FormSubmissionId = submission.Id,
            ActorUserId = currentUserId,
            Action = WorkflowAction.Updated,
            FromStatus = SubmissionStatus.Draft,
            ToStatus = SubmissionStatus.Draft,
            Comment = "Taslak güncellendi.",
            CreatedAt = now
        }, ct);

        await submissionRepository.SaveChangesAsync(ct);

        var updated = await submissionRepository.GetByIdWithDetailsAsync(submission.Id, ct)!;
        return ToDetailResponse(updated!);
    }

    public async Task<SubmissionDetailResponse> SubmitAsync(
        Guid id,
        Guid currentUserId,
        CancellationToken ct = default)
    {
        var submission = await submissionRepository.GetByIdWithDetailsAsync(id, ct)
            ?? throw new KeyNotFoundException("Talep bulunamadı.");

        if (submission.SubmittedByUserId != currentUserId)
            throw new ForbiddenAccessException("Sadece kendi talebinizi onaya gönderebilirsiniz.");

        var nextStatus = SubmissionWorkflow.Transition(submission.Status, WorkflowAction.Submitted);

        var fields = DeserializeFields(submission.FormDefinition.SchemaJson);
        using var doc = JsonDocument.Parse(submission.DataJson);
        var errors = validator.Validate(fields, doc.RootElement, enforceRequired: true);
        if (errors.Count > 0)
            throw new ArgumentException(string.Join(" ", errors));

        var now = DateTime.UtcNow;
        var previousStatus = submission.Status;
        submission.Status = nextStatus;
        submission.SubmittedAt = now;
        submission.UpdatedAt = now;

        await submissionRepository.AddHistoryAsync(new SubmissionHistory
        {
            FormSubmissionId = submission.Id,
            ActorUserId = currentUserId,
            Action = WorkflowAction.Submitted,
            FromStatus = previousStatus,
            ToStatus = nextStatus,
            Comment = "Onaya gönderildi.",
            CreatedAt = now
        }, ct);

        await submissionRepository.SaveChangesAsync(ct);

        var updated = await submissionRepository.GetByIdWithDetailsAsync(submission.Id, ct)!;
        return ToDetailResponse(updated!);
    }

    private static List<FormFieldSchemaDto> DeserializeFields(string schemaJson)
    {
        var schema = JsonSerializer.Deserialize<FormSchemaDto>(schemaJson, JsonOptions);
        return schema?.Fields.OrderBy(f => f.Order).ToList() ?? [];
    }

    private static SubmissionDetailResponse ToDetailResponse(FormSubmission s)
    {
        var dataElement = JsonSerializer.Deserialize<JsonElement>(s.DataJson);
        var fields = DeserializeFields(s.FormDefinition.SchemaJson);

        var histories = s.Histories
            .OrderBy(h => h.CreatedAt)
            .Select(h => new SubmissionHistoryItemResponse(
                h.Id,
                h.ActorUser.FullName,
                h.Action.ToString(),
                h.FromStatus?.ToString(),
                h.ToStatus.ToString(),
                h.Comment,
                h.CreatedAt))
            .ToList();

        return new SubmissionDetailResponse(
            s.Id,
            s.FormDefinitionId,
            s.FormDefinition.Name,
            s.SubmittedByUserId,
            s.SubmittedByUser.FullName,
            s.Status.ToString(),
            dataElement,
            fields,
            s.CreatedAt,
            s.UpdatedAt,
            s.SubmittedAt,
            histories);
    }
        public async Task<List<SubmissionListItemResponse>> GetListAsync(
        SubmissionFilterQuery filter,
        Guid currentUserId,
        string currentUserRole,
        CancellationToken ct = default)
    {
        SubmissionStatus? parsedStatus = null;
        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            if (!Enum.TryParse<SubmissionStatus>(filter.Status.Trim(), ignoreCase: true, out var statusValue))
                throw new ArgumentException($"Geçersiz durum filtresi: '{filter.Status}'.");

            parsedStatus = statusValue;
        }

        // Rol bazlı görünürlük kuralları
        Guid? ownerFilter = currentUserRole == nameof(UserRole.Employee) ? currentUserId : null;
        bool excludeDrafts = currentUserRole == nameof(UserRole.Manager);

        var items = await submissionRepository.GetFilteredAsync(
            ownerFilter,
            excludeDrafts,
            filter.FormDefinitionId,
            parsedStatus,
            ct);

        // Arama: Form adı, talep eden kişi ve dinamik JSON veri içinde arama
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            items = items.Where(s =>
                s.FormDefinition.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                s.SubmittedByUser.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                s.DataJson.Contains(term, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        return items.Select(s => new SubmissionListItemResponse(
            s.Id,
            s.FormDefinitionId,
            s.FormDefinition.Name,
            s.SubmittedByUserId,
            s.SubmittedByUser.FullName,
            s.Status.ToString(),
            s.CreatedAt,
            s.UpdatedAt,
            s.SubmittedAt
        )).ToList();
    }

    public async Task<SubmissionDetailResponse> ApproveAsync(
        Guid id,
        ApprovalDecisionRequest request,
        Guid managerUserId,
        CancellationToken ct = default)
    {
        var submission = await submissionRepository.GetByIdWithDetailsAsync(id, ct)
            ?? throw new KeyNotFoundException("Talep bulunamadı.");

        var nextStatus = SubmissionWorkflow.Transition(submission.Status, WorkflowAction.Approved);
        var previousStatus = submission.Status;
        var now = DateTime.UtcNow;

        submission.Status = nextStatus;
        submission.UpdatedAt = now;

        await submissionRepository.AddHistoryAsync(new SubmissionHistory
        {
            FormSubmissionId = submission.Id,
            ActorUserId = managerUserId,
            Action = WorkflowAction.Approved,
            FromStatus = previousStatus,
            ToStatus = nextStatus,
            Comment = string.IsNullOrWhiteSpace(request.Comment) ? "Onaylandı." : request.Comment.Trim(),
            CreatedAt = now
        }, ct);

        await submissionRepository.SaveChangesAsync(ct);

        var updated = await submissionRepository.GetByIdWithDetailsAsync(submission.Id, ct)!;
        return ToDetailResponse(updated!);
    }

    public async Task<SubmissionDetailResponse> RejectAsync(
        Guid id,
        ApprovalDecisionRequest request,
        Guid managerUserId,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Comment))
            throw new ArgumentException("Reddetme işlemi için red nedeni (açıklama) zorunludur.");

        var submission = await submissionRepository.GetByIdWithDetailsAsync(id, ct)
            ?? throw new KeyNotFoundException("Talep bulunamadı.");

        var nextStatus = SubmissionWorkflow.Transition(submission.Status, WorkflowAction.Rejected);
        var previousStatus = submission.Status;
        var now = DateTime.UtcNow;

        submission.Status = nextStatus;
        submission.UpdatedAt = now;

        await submissionRepository.AddHistoryAsync(new SubmissionHistory
        {
            FormSubmissionId = submission.Id,
            ActorUserId = managerUserId,
            Action = WorkflowAction.Rejected,
            FromStatus = previousStatus,
            ToStatus = nextStatus,
            Comment = request.Comment.Trim(),
            CreatedAt = now
        }, ct);

        await submissionRepository.SaveChangesAsync(ct);

        var updated = await submissionRepository.GetByIdWithDetailsAsync(submission.Id, ct)!;
        return ToDetailResponse(updated!);
    }
}