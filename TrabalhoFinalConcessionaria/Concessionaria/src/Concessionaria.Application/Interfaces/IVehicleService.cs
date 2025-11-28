using Concessionaria.Application.DTOs;

namespace Concessionaria.Application.Interfaces
{
    public interface IVehicleService
    {
        Task<IEnumerable<VehicleDto>> GetAllAsync();
        Task<VehicleDto?> GetByIdAsync(int id);
        Task<VehicleDto> CreateAsync(CreateVehicleViewModel vm);
        Task<bool> UpdateAsync(int id, CreateVehicleViewModel vm);
        Task<bool> DeleteAsync(int id);
    }
}
