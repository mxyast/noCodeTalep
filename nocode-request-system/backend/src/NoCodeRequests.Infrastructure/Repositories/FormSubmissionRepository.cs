using Microsoft.EntityFrameworkCore;
using NoCodeRequests.Application.Interfaces;
using NoCodeRequests.Domain.Entities;
using NoCodeRequests.Domain.Enums;
using NoCodeRequests.Infrastructure.Persistence;

namespace NoCodeRequests.Infrastructure.Repositories;

public class FormSubmissionRepository(AppDbContext db) : IFormSubmissionRepository
{
    public Task<FormSubmission?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default) =>
        db.FormSubmissions
            .Include(s => s.FormDefinition)
            .Include(s => s.SubmittedByUser)
            .Include(s => s.Histories)
                .ThenInclude(h => h.ActorUser)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task AddAsync(FormSubmission submission, CancellationToken ct = default) =>
        await db.FormSubmissions.AddAsync(submission, ct);

    public async Task AddHistoryAsync(SubmissionHistory history, CancellationToken ct = default) =>
        await db.SubmissionHistories.AddAsync(history, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);

        public Task<List<FormSubmission>> GetFilteredAsync(
        Guid? submittedByUserId,
        bool excludeDrafts,
        Guid? formDefinitionId,
        SubmissionStatus? status,
        CancellationToken ct = default)
    {
        var query = db.FormSubmissions
            .AsNoTracking()
            .Include(s => s.FormDefinition)
            .Include(s => s.SubmittedByUser)
            .AsQueryable();

        if (submittedByUserId.HasValue)
            query = query.Where(s => s.SubmittedByUserId == submittedByUserId.Value);

        if (excludeDrafts)
            query = query.Where(s => s.Status != SubmissionStatus.Draft);

        if (formDefinitionId.HasValue)
            query = query.Where(s => s.FormDefinitionId == formDefinitionId.Value);

        if (status.HasValue)
            query = query.Where(s => s.Status == status.Value);

        return query
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync(ct);
    }
}