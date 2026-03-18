using Application.Features.Audit.Queries;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Mappings;

public class AuditMappingProfile : Profile
{
    public AuditMappingProfile()
    {
        CreateMap<AuditLog, AuditLogDto>();
    }
}