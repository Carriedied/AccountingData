using Domain.Common;
using Domain.Events.BusinessAccount;

namespace Domain.Entities;

public class Tenant : AggregateRoot
{
    public string Name { get; private set; }
    public string BusinessType { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Tenant()
    {
    }

    public Tenant(string name, string businessType)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Название компании обязательно.");

        Name = name;
        BusinessType = businessType;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        AddDomainEvent(new TenantDeactivatedEvent(Id));
    }

    public void Activate()
    {
        if (IsActive)
            return;

        IsActive = true;
        AddDomainEvent(new TenantActivatedEvent(Id));
    }
}