using Concessionaria.Domain.Entities;

namespace Concessionaria.Infrastructure.Repositories
{
    public interface IVehicleRepository
    {
        Task<IEnumerable<Vehicle>> GetAllWithBrandAsync();
        Task<Vehicle?> GetByIdWithBrandAsync(int id);
        Task<Vehicle?> GetByIdAsync(int id);
        Task AddAsync(Vehicle vehicle);
        void Update(Vehicle vehicle);
        void Delete(Vehicle vehicle);
    }
}
