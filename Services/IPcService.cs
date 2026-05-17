using Task7.DTOs;

namespace Task7.Services
{
    public interface IPcService
    {
        Task<IEnumerable<PcResponseDTO>> GetAllAsync();

        Task<IEnumerable<ComponentResponseDTO>> GetComponentsAsync(int id);

        Task<PcResponseDTO> CreateAsync(PcCreateDTO dto);

        Task<bool> UpdateAsync(int id, PcCreateDTO dto);

        Task<bool> DeleteAsync(int id);
    }
}
