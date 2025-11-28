using Concessionaria.Domain.Entities;
using Concessionaria.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Concessionaria.Infrastructure.Repositories
{
    public class VehicleRepository : IVehicleRepository
    {
        private readonly ConcessionariaDbContext _context;
        public VehicleRepository(ConcessionariaDbContext context) => _context = context;

        public async Task AddAsync(Vehicle vehicle) => await _context.Vehicles.AddAsync(vehicle);

        public void Delete(Vehicle vehicle) => _context.Vehicles.Remove(vehicle);

        public async Task<IEnumerable<Vehicle>> GetAllWithBrandAsync()
            => await _context.Vehicles.Include(v => v.Brand).AsNoTracking().ToListAsync();

        public async Task<Vehicle?> GetByIdAsync(int id) => await _context.Vehicles.FindAsync(id);

        public async Task<Vehicle?> GetByIdWithBrandAsync(int id)
            => await _context.Vehicles.Include(v => v.Brand).FirstOrDefaultAsync(v => v.Id == id);

        public void Update(Vehicle vehicle) => _context.Vehicles.Update(vehicle);
    }
}
