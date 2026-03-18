using Domain.Common;
using Domain.Interfaces;

namespace Domain.Entities;

public class User : AggregateRoot, ITenantEntity
{
    public Guid TenantId { get; private set; }
    public string Email { get; private set; }
    public string Role { get; private set; }
    public string FullName { get; private set; }

    private User()
    {
    }

    public User(Guid tenantId, string email, string role, string fullName)
    {
        TenantId = tenantId;
        Email = email.ToLower();
        Role = role;
        FullName = fullName;
    }

    public void ChangeRole(string newRole)
    {
        Role = newRole;
    }
}