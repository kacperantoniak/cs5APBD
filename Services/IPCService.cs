using cs5APBD.Models.DTOs;

namespace cs5APBD.Services
{
    public interface IPCService
    {
        Task<List<PcResponseDto>> GetAllPcsAsync();
        Task<PcWithComponentsDto?> GetPcWithComponentsAsync(int id);
        Task<PcResponseDto> CreatePcAsync(CreatePcRequestDto dto);
        Task<PcResponseDto?> UpdatePcAsync(int id, UpdatePcRequestDto dto);
        Task<bool> DeletePcAsync(int id);
    }
}
