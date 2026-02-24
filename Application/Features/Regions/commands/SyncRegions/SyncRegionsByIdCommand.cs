using Application.Interfaces;
using Application.Specifications;
using Application.Wrappers;
using Domain.Entities;
using MediatR;

namespace Application.Features.Regions.commands.SyncRegions
{
    public class SyncRegionsByIdCommand:IRequest<Response<int>>
    {
        public int Id { get; set; }

        public SyncRegionsByIdCommand(int id)
        {
            Id = id;
        }

        public class SyncRegionsByIdCommandHandler : IRequestHandler<SyncRegionsByIdCommand, Response<int>>
        {
            private readonly IRepositoryAsync<Region> _repository;
            private readonly IExternalRegionService _externalRegion;

            public SyncRegionsByIdCommandHandler(IRepositoryAsync<Region> repository,
                IExternalRegionService externalRegionService)
            {
                _externalRegion = externalRegionService;
                _repository = repository;
            }
            public async Task<Response<int>> Handle(SyncRegionsByIdCommand request, CancellationToken cancellationToken)
            {
                var externalRegions = await _externalRegion.GetByIdAsync(request.Id);
                if (externalRegions == null)
                {
                    return new Response<int>("No existe en la API externa");
                }

                var spc = new RegionByExternalIdSpecification(externalRegions.Id);
                var existing = await _repository.FirstOrDefaultAsync(spc);

                if (existing == null)
                {
                    var newRegion = new Region
                    {
                        ExternalId = externalRegions.Id,
                        Name = externalRegions.Name,
                        Description = externalRegions.Description,
                        State = 1
                    };
                    await _repository.AddAsync(newRegion);
                }
                else
                {
                    existing.Name = externalRegions.Name;
                    existing.Description = externalRegions.Description;
                    await _repository.UpdateAsync(existing);
                }
             return new Response<int>(externalRegions.Id,"Sincronización individual completada");
            }
        }
    }
}
