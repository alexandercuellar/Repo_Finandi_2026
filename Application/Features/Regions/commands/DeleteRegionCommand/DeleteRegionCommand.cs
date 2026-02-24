using Application.Interfaces;
using Application.Wrappers;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Regions.commands.DeleteRegionCommand
{
    public class DeleteRegionCommand : IRequest<Response<int>>
    {
        public int Id { get; set; }
    }

    public class DeleteRegionCommandHaler: IRequestHandler<DeleteRegionCommand, Response<int>>
    {
        private readonly IRepositoryAsync<Region> _repositoryAsync;

        public DeleteRegionCommandHaler(IRepositoryAsync<Region> repositoryAsync, IMapper mapper)
        {
            _repositoryAsync = repositoryAsync;
        }

        public async Task<Response<int>> Handle(DeleteRegionCommand request, CancellationToken cancellationToken)
        {
            var data = await _repositoryAsync.GetByIdAsync(request.Id);
            if (data == null || data.State != 1)
                throw new KeyNotFoundException($"Region activa no encontrada con el id {request.Id}");
            data.State= 0;
            await _repositoryAsync.UpdateAsync(data);
            return new Response<int>(data.Id);
        }
    }

}
