using Concessionaria.Application.DTOs;
using Concessionaria.Application.Interfaces;
using Concessionaria.Domain.Entities;
using Concessionaria.Infrastructure.Repositories;
using Concessionaria.Infrastructure.Data;
using Mapster;

namespace Concessionaria.Application.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly IVehicleRepository _vehicleRepository;
        private readonly ConcessionariaDbContext _context;

        public VehicleService(IVehicleRepository vehicleRepository, ConcessionariaDbContext context)
        {
            _vehicleRepository = vehicleRepository;
            _context = context;
        }

        public async Task<IEnumerable<VehicleDto>> GetAllAsync()
        {
            var vehicles = await _vehicleRepository.GetAllWithBrandAsync();
            return vehicles.Adapt<List<VehicleDto>>();
        }

        public async Task<VehicleDto?> GetByIdAsync(int id)
        {
            var entity = await _vehicleRepository.GetByIdWithBrandAsync(id);
            return entity?.Adapt<VehicleDto>();
        }

        public async Task<VehicleDto> CreateAsync(CreateVehicleViewModel vm)
        {
            var entity = vm.Adapt<Vehicle>();
            await _vehicleRepository.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity.Adapt<VehicleDto>();
        }

        public async Task<bool> UpdateAsync(int id, CreateVehicleViewModel vm)
        {
            var existing = await _vehicleRepository.GetByIdAsync(id);
            if (existing == null) return false;

            vm.Adapt(existing);
            _vehicleRepository.Update(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _vehicleRepository.GetByIdAsync(id);
            if (existing == null) return false;

            _vehicleRepository.Delete(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
