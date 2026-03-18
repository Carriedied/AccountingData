using Domain.Interfaces;

namespace Domain.Events.Contacts;

public record AssetExpiryScheduledEvent(Guid AssetId, DateTime ExpiryDate) : IDomainEvent;