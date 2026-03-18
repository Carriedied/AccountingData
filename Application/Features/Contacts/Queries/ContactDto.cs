namespace Application.Features.Contacts.Queries;

public record ContactDto(
    Guid Id, 
    string Name, 
    string Type,
    string? Phone, 
    string? Email,
    Dictionary<string, object> Data);