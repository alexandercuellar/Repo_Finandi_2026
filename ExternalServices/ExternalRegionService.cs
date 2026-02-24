using Application.DTOs;
using Application.Interfaces;
using System.Text.Json;

namespace ExternalServices
{
    public class ExternalRegionService : IExternalRegionService
    {
        private readonly HttpClient _httpClient;

        public ExternalRegionService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<List<ExternalRegionDto>> GetAllAsync()
        {
            var respuesta = await _httpClient.GetAsync("api/v1/Region");

            if (!respuesta.IsSuccessStatusCode)
                throw new Exception("Error al consumir API externa");
            var content = await respuesta.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ExternalRegionDto>>
                 (
                   content,
                   new JsonSerializerOptions
                   {
                       PropertyNameCaseInsensitive = true
                   }
                ) ?? new List<ExternalRegionDto>();
        }

        public async Task<ExternalRegionDto> GetByIdAsync(int id)
        {
            var respuesta = await _httpClient.GetAsync($"api/v1/Region/{id}");
            if (!respuesta.IsSuccessStatusCode)
                return null;
            var content = await respuesta.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ExternalRegionDto>
                 (
                   content,
                   new JsonSerializerOptions
                   {
                       PropertyNameCaseInsensitive = true
                   }
                );

        }
    }
}
