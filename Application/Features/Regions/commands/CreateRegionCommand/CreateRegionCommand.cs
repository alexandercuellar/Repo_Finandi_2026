using Application.Interfaces;
using Application.Wrappers;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Regions.commandas.CreateRegionCommand
{
    public class CreateRegionCommand : IRequest<Response<int>>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        //public int State { get; set; }
    }

    public class CreateRegionCommandHandler : IRequestHandler<CreateRegionCommand, Response<int>>
    {

        private readonly IRepositoryAsync<Region> _repositoryAsync;
        private readonly IMapper _mapper;

        public CreateRegionCommandHandler(IRepositoryAsync<Region> repositoryAsync, IMapper mapper)
        {
            _repositoryAsync = repositoryAsync;
            _mapper = mapper;
        }
        public async Task<Response<int>> Handle(CreateRegionCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Region>(request);
            entity.State = 1;
            var data = await _repositoryAsync.AddAsync(entity);
            return new Response<int>(data.Id);
        }
    }
}
