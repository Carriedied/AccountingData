using Domain.Common;
using Domain.Events.Contacts;
using Domain.Interfaces;

namespace Domain.Entities;

public class Asset : AggregateRoot, ITenantEntity
{
    public Guid TenantId { get; private set; }
    public string Name { get; private set; }
    public string AssetType { get; private set; }

    public Dictionary<string, object> Data { get; private set; } = new();

    public DateTime? ExpiryDate { get; private set; }

    private Asset()
    {
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName)) 
            throw new DomainException("Имя актива не может быть пустым.");
        
        Name = newName;
    }
    
    public Asset(Guid tenantId, string name, string assetType)
    {
        TenantId = tenantId;
        Name = name;
        AssetType = assetType;
    }

    public void UpdateMetadata(string key, object value)
    {
        Data[key] = value;
    }

    public void SetExpiryDate(DateTime? date)
    {
        ExpiryDate = date;
        
        if (date.HasValue)
            AddDomainEvent(new AssetExpiryScheduledEvent(Id, date.Value));
    }
}