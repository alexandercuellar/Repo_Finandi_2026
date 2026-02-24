using Application.DTOs;
using Application.Interfaces;
using Application.Wrappers;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Regions.Queries.GetRegionById
{
    public class GetRegionByIdQuery: IRequest<Response<RegionDTO>>
    {
        public int Id { get; set; }
        public class GetRegionByIdQueryHandler : IRequestHandler<GetRegionByIdQuery, Response<RegionDTO>>
        {
            private readonly IRepositoryAsync<Region> _repositoryAsync;
            private readonly IMapper _mapper;

            public GetRegionByIdQueryHandler(IRepositoryAsync<Region> repositoryAsync, IMapper mapper)
            {
                _repositoryAsync = repositoryAsync;
                _mapper = mapper;
            }

            public async Task<Response<RegionDTO>> Handle(GetRegionByIdQuery request, CancellationToken cancellationToken)
            {
                var data = await _repositoryAsync.GetByIdAsync(request.Id);
                if (data == null || data.State!=1)
                    throw new KeyNotFoundException($"Region activa no encontrado con el id {request.Id}");
                var dto = _mapper.Map<RegionDTO>(data);
                return new Response<RegionDTO>(dto);
            }
        }
    }
}
