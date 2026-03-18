using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    private readonly ITenantProvider _tenantProvider;
    private readonly IPublisher _publisher;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options, 
        ITenantProvider tenantProvider,
        IPublisher publisher)
        : base(options)
    {
        _tenantProvider = tenantProvider;
        _publisher = publisher;
    }
    
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(ITenantEntity).IsAssignableFrom(entityType.ClrType))
            {
                modelBuilder.Entity(entityType.ClrType)
                    .HasQueryFilter(CreateTenantFilterExpression(entityType.ClrType));
            }
        }
        
        ApplyEntityConfigurations(modelBuilder);
    }
    
    private void ApplyEntityConfigurations(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(builder =>
        {
            builder.ToTable("AuditLogs");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Details).HasColumnType("jsonb"); // Для хранения JSON данных события
        });
        
        modelBuilder.Entity<Asset>(builder =>
        {
            builder.ToTable("Assets");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Data).HasColumnType("jsonb");
        });
        
        modelBuilder.Entity<Contact>(builder =>
        {
            builder.ToTable("Contacts");
            builder.Property(x => x.Data).HasColumnType("jsonb");
        });
        
        modelBuilder.Entity<Warehouse>(builder =>
        {
            builder.ToTable("Warehouses");
            builder.HasMany(x => x.Items)
                .WithOne()
                .HasForeignKey(x => x.WarehouseId)
                .OnDelete(DeleteBehavior.Cascade);

            var navigation = builder.Metadata.FindNavigation(nameof(Warehouse.Items));
            navigation?.SetPropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<InventoryItem>(builder => builder.ToTable("InventoryItems"));
        
        modelBuilder.Entity<WorkOrder>(builder =>
        {
            builder.ToTable("WorkOrders");
            builder.HasMany(x => x.Lines)
                .WithOne()
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            var navigation = builder.Metadata.FindNavigation(nameof(WorkOrder.Lines));
            navigation?.SetPropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<OrderLine>(builder =>
        {
            builder.ToTable("OrderLines");
            builder.OwnsOne(x => x.Price, p =>
            {
                p.Property(m => m.Amount).HasColumnName("PriceAmount");
                p.Property(m => m.Currency).HasColumnName("PriceCurrency").HasMaxLength(3);
            });
        });
        
        modelBuilder.Entity<Transaction>(builder =>
        {
            builder.ToTable("Transactions");
            builder.OwnsOne(x => x.Amount); // Тоже Money
        });
        
        modelBuilder.Entity<Tenant>(builder => builder.ToTable("Tenants"));
        modelBuilder.Entity<User>(builder => builder.ToTable("Users"));
    }
    
    private System.Linq.Expressions.LambdaExpression CreateTenantFilterExpression(Type type)
    {
        var parameter = System.Linq.Expressions.Expression.Parameter(type, "e");
        var property = System.Linq.Expressions.Expression.Property(parameter, "TenantId");
        var tenantId = System.Linq.Expressions.Expression.Constant(_tenantProvider.GetTenantId());
        var equal = System.Linq.Expressions.Expression.Equal(property, tenantId);
        return System.Linq.Expressions.Expression.Lambda(equal, parameter);
    }
    
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyTenantId();
    
        var domainEvents = GetDomainEvents();
    
        var result = await base.SaveChangesAsync(cancellationToken);
    
        await PublishDomainEvents(domainEvents);

        return result;
    }

    private void ApplyTenantId()
    {
        var entries = ChangeTracker.Entries<ITenantEntity>()
            .Where(e => e.State == EntityState.Added);

        var currentTenantId = _tenantProvider.GetTenantId();

        foreach (var entry in entries)
        {
            var property = entry.Entity.GetType().GetProperty(nameof(ITenantEntity.TenantId));
        
            if (property != null && property.CanWrite)
            {
                property.SetValue(entry.Entity, currentTenantId);
            }
        }
    }

    private List<IDomainEvent> GetDomainEvents()
    {
        var aggregateRoots = ChangeTracker.Entries<AggregateRoot>()
            .Where(x => x.Entity.DomainEvents.Any())
            .Select(x => x.Entity)
            .ToList();

        var events = aggregateRoots.SelectMany(x => x.DomainEvents).ToList();
    
        aggregateRoots.ForEach(x => x.ClearDomainEvents());

        return events;
    }

    private async Task PublishDomainEvents(List<IDomainEvent> events)
    {
        foreach (var domainEvent in events)
        {
            await _publisher.Publish(domainEvent);
        }
    }
}