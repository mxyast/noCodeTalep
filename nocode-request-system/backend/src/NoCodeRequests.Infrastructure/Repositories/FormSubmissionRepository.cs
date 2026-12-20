using Microsoft.EntityFrameworkCore;
using NoCodeRequests.Application.Interfaces;
using NoCodeRequests.Domain.Entities;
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
}