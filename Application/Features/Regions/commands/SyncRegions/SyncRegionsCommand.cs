using Application.Interfaces;
using Application.Specifications;
using Application.Wrappers;
using Domain.Entities;
using MediatR;

namespace Application.Features.Regions.commands.SyncRegions
{
    public class SyncRegionsCommand:IRequest<Response<int>>
    {
        public class SyncRegionsCommandHandler : IRequestHandler<SyncRegionsCommand, Response<int>>
        {
            private readonly IRepositoryAsync<Region> _repository;
            private readonly IExternalRegionService _externalRegion;

            public SyncRegionsCommandHandler(IRepositoryAsync<Region> repository,
                IExternalRegionService externalRegionService)
            {
                _externalRegion = externalRegionService;
                _repository = repository;
            }
            public async Task<Response<int>> Handle(SyncRegionsCommand request, CancellationToken cancellationToken)
            {
                var externalRegions = await _externalRegion.GetAllAsync();
                int processed = 0;

                foreach (var external in externalRegions)
                {
                    var spc = new RegionByExternalIdSpecification(external.Id);
                    var existing = await _repository.FirstOrDefaultAsync(spc);

                    if (existing == null)
                    {
                        var newRegion = new Region
                        {
                            ExternalId = external.Id,
                            Name = external.Name,
                            Description = external.Description,
                            State = 1
                        };
                        await _repository.AddAsync(newRegion);
                    }else
                    {
                        existing.Name=external.Name;
                        existing.Description=external.Description;
                        await _repository.UpdateAsync(existing);
                    }
                    processed++;
                }
                return new Response<int>(processed,"Sincronización completada");
            }
        }
    }
}
