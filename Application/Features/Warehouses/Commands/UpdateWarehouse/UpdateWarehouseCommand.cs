using MediatR;

namespace Application.Features.Warehouses.Commands.UpdateWarehouse;

public record UpdateWarehouseCommand(Guid Id, string NewName) : IRequest;