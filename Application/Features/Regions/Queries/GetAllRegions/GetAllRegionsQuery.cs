using Application.DTOs;
using Application.Interfaces;
using Application.Specifications;
using Application.Wrappers;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Regions.Queries.GetAllRegions
{
    public class GetAllRegionsQuery:IRequest<Response<List<RegionDTO>>>
    {
      
        public class GetAllRegionsQueryHandler : IRequestHandler<GetAllRegionsQuery, Response<List<RegionDTO>>>
        {
            private readonly IRepositoryAsync<Region> _repositoryAsync;
            private readonly IMapper _mapper;

            public GetAllRegionsQueryHandler(IRepositoryAsync<Region> repositoryAsync, IMapper mapper)
            {
                _repositoryAsync = repositoryAsync;
                _mapper = mapper;
            }

            public async Task<Response<List<RegionDTO>>> Handle(GetAllRegionsQuery request, CancellationToken cancellationToken)
            {
                var spc= new ActiveRegionsSpecification();
                var data = await _repositoryAsync.ListAsync(spc, cancellationToken);
                var dto = _mapper.Map<List<RegionDTO>>(data);
                return new Response<List<RegionDTO>>(dto);
            }
        }
    }
}
