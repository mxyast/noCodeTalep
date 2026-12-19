using Microsoft.EntityFrameworkCore;
using NoCodeRequests.Application.Interfaces;
using NoCodeRequests.Domain.Entities;
using NoCodeRequests.Infrastructure.Persistence;

namespace NoCodeRequests.Infrastructure.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email.ToLower() == email, ct);

    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, ct);
}