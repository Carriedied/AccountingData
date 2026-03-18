using MediatR;

namespace Application.Features.Warehouses.Commands.CreateWarehouse;

public record CreateWarehouseCommand(string Name) : IRequest<Guid>;