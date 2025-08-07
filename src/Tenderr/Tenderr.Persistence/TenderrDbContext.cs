using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Tenderr.Application.Common.Interfaces.Persistence.Design;
using Tenderr.Domain.Common;
using Tenderr.Domain.Entities;

namespace Tenderr.Persistence;

public class TenderrDbContext(DbContextOptions<TenderrDbContext> options) : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options), IUnitOfWork
{
    public DbSet<Account> Accounts { get; set; } = null!;
    public DbSet<Organization> Organizations { get; set; } = null!;
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
    public DbSet<EmailVerification> EmailVerifications { get; set; } = null!;
    public DbSet<PasswordResetToken> PasswordResetTokens { get; set; } = null!;

    private readonly IMediator? _mediator;
    public TenderrDbContext(DbContextOptions<TenderrDbContext> options, IMediator mediator)
        : this(options) =>
        _mediator = mediator;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(TenderrDbContext).Assembly);
    }
    
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _DispatchDomainEventsAsync();
        _setAuditableEntityProperties();

        return await base.SaveChangesAsync(cancellationToken);
    }
    
    private void _setAuditableEntityProperties()
    {
        var entries = ChangeTracker
            .Entries<IBaseEntity>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified);

        foreach (var entityEntry in entries)
        {
            entityEntry.Entity.UpdatedAt = DateTime.UtcNow;

            if (entityEntry.State == EntityState.Added)
            {
                entityEntry.Entity.CreatedAt = DateTime.UtcNow;
            }
        }
    }

    private async Task _DispatchDomainEventsAsync()
    {
        if (_mediator is null)
        {
            return;
        }

        var domainEventEntities = ChangeTracker.Entries<IHasDomainEvents>()
            .Select(entry => entry.Entity)
            .Where(entity => entity.DomainEvents.Any())
            .ToList();

        foreach (var entity in domainEventEntities)
        {
            var events = entity.DomainEvents.ToList();
            entity.ClearDomainEvents();
            
            foreach (var domainEvent in events)
            {
                await _mediator.Publish(domainEvent);
            }
        }
    }

}
