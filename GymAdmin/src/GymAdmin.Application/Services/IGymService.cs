using GymAdmin.Application.DTOs.Gyms;

namespace GymAdmin.Application.Services;

public interface IGymService
{
    Task<List<GymDto>> GetAllAsync();
    Task<GymDto?> GetByIdAsync(int id);
    Task<GymDto> CreateAsync(CreateGymRequest request);
    Task<GymDto> UpdateAsync(int id, UpdateGymRequest request);
    Task<GymDto> ToggleStatusAsync(int id);
    Task<GymDto> UpdateLogoAsync(int id, byte[] data, string contentType);
    Task<GymDto> RemoveLogoAsync(int id);
    Task<(byte[] Data, string ContentType)?> GetLogoAsync(int id);
}
