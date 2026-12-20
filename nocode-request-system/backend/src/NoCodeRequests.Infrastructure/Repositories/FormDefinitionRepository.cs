using Microsoft.EntityFrameworkCore;
using NoCodeRequests.Application.Interfaces;
using NoCodeRequests.Domain.Entities;
using NoCodeRequests.Infrastructure.Persistence;

namespace NoCodeRequests.Infrastructure.Repositories;

public class FormDefinitionRepository(AppDbContext db) : IFormDefinitionRepository
{
    public Task<List<FormDefinition>> GetAllAsync(bool includeInactive, CancellationToken ct = default)
    {
        var query = db.FormDefinitions.AsNoTracking();

        if (!includeInactive)
            query = query.Where(f => f.IsActive);

        return query.OrderByDescending(f => f.CreatedAt).ToListAsync(ct);
    }

    public Task<FormDefinition?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.FormDefinitions.FirstOrDefaultAsync(f => f.Id == id, ct);

    public async Task AddAsync(FormDefinition form, CancellationToken ct = default) =>
        await db.FormDefinitions.AddAsync(form, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);
}