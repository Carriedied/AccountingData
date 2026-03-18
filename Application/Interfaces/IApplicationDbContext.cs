using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Tenant> Tenants { get; }
    DbSet<User> Users { get; }
    DbSet<Asset> Assets { get; }
    DbSet<Contact> Contacts { get; }
    DbSet<Warehouse> Warehouses { get; }
    DbSet<WorkOrder> WorkOrders { get; }
    DbSet<Transaction> Transactions { get; }
    DbSet<AuditLog> AuditLogs { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}