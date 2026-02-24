using Application.Interfaces;
using Application.Wrappers;
using Domain.Entities;
using MediatR;

namespace Application.Features.Regions.commandas.UpdateRegionCommand
{
    public class UpdateRegionCommand : IRequest<Response<int>>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class UpdateRegionCommandHandler : IRequestHandler<UpdateRegionCommand, Response<int>>
    {
        private readonly IRepositoryAsync<Region> _repositoryAsync;

        public UpdateRegionCommandHandler(IRepositoryAsync<Region> repositoryAsync)
        {
            _repositoryAsync = repositoryAsync;
        }

        public async Task<Response<int>> Handle(UpdateRegionCommand request, CancellationToken cancellationToken)
        {
           var data = await _repositoryAsync.GetByIdAsync(request.Id);
            if (data == null || data.State != 1)
                throw new KeyNotFoundException($"Region activa no encontrada con el id {request.Id}");
            data.Name = request.Name;
            data.Description = request.Description;
            await _repositoryAsync.UpdateAsync(data);
            return new Response<int>(data.Id);
        }
    }
}
