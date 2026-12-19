using Microsoft.EntityFrameworkCore;
using NoCodeRequests.Domain.Entities;

namespace NoCodeRequests.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<User> Users { get; set; }
    public DbSet<FormDefinition> FormDefinitions { get; set; }
    public DbSet<FormSubmission> FormSubmissions { get; set; }
    public DbSet<SubmissionHistory> SubmissionHistories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

}
