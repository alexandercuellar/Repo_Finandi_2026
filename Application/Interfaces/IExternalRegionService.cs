using Application.DTOs;

namespace Application.Interfaces
{
    public interface IExternalRegionService
    {
        Task<List<ExternalRegionDto>> GetAllAsync();
        Task<ExternalRegionDto?> GetByIdAsync(int id);

    }
}
