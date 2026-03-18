using MediatR;

namespace Application.Features.Warehouses.Queries.GetGlobalStock;

public record GetGlobalStockQuery : IRequest<List<GlobalStockDto>>;