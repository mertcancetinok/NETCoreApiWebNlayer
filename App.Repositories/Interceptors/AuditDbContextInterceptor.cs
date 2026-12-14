using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace App.Repositories.Interceptors;

public class AuditDbContextInterceptor : SaveChangesInterceptor
{
    private static readonly Dictionary<EntityState, Action<DbContext, IAuditEntity>> Behaviors = new()
    {
        { EntityState.Added, AddBehavior },
        { EntityState.Modified, ModifiedBehavior }
    };
    private static void AddBehavior(DbContext context, IAuditEntity auditEntity)
    {
        auditEntity.CreatedDate = DateTime.Now;
        auditEntity.UpdatedDate = null;
    }

    private static void ModifiedBehavior(DbContext context, IAuditEntity auditEntity)
    {
        auditEntity.UpdatedDate = DateTime.Now;
        context.Entry(auditEntity).Property(x => x.CreatedDate).IsModified = false;
    }

    private static void UpdateAuditFields(DbContext? context)
    {
        if (context is null) return;

        foreach (var entityEntry in context.ChangeTracker.Entries().ToList())
        {
            if (entityEntry.Entity is not IAuditEntity auditEntity) continue;
            if (Behaviors.TryGetValue(entityEntry.State, out var behavior))
            {
                behavior(context, auditEntity);
            }
        }
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        UpdateAuditFields(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        UpdateAuditFields(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}
