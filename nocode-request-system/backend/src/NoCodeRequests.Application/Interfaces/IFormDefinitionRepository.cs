using NoCodeRequests.Domain.Entities;

namespace NoCodeRequests.Application.Interfaces;

public interface IFormDefinitionRepository
{
    Task<List<FormDefinition>> GetAllAsync(bool includeInactive, CancellationToken ct = default);
    Task<FormDefinition?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(FormDefinition form, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}