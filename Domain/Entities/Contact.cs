using Domain.Common;
using Domain.Interfaces;

namespace Domain.Entities;

public class Contact : AggregateRoot, ITenantEntity
{
    public Guid TenantId { get; private set; }
    public string Name { get; private set; }
    public string Phone { get; private set; }
    public string Email { get; private set; }
    public string Type { get; private set; }

    public Dictionary<string, object> Data { get; private set; } = new();

    private Contact()
    {
    }

    public Contact(Guid tenantId, string name, string type, string phone = null, string email = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Имя контакта обязательно.");

        TenantId = tenantId;
        Name = name;
        Type = type;
        Phone = phone;
        Email = email;
    }

    public void UpdateMetadata(string key, object value) => Data[key] = value;
    
    public void UpdateInfo(string name, string? phone, string? email)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Имя контакта не может быть пустым.");
            
        Phone = phone ?? string.Empty;
        Email = email ?? string.Empty;
        
        Name = name;
        Phone = phone;
        Email = email;
    }
}