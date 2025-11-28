using Concessionaria.Domain.Entities;
using Concessionaria.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Concessionaria.Infrastructure.Repositories
{
    public class BrandRepository : IBrandRepository
    {
        private readonly ConcessionariaDbContext _context;
        public BrandRepository(ConcessionariaDbContext context) => _context = context;

        public async Task AddAsync(Brand brand) => await _context.Brands.AddAsync(brand);

        public void Delete(Brand brand) => _context.Brands.Remove(brand);

        public async Task<IEnumerable<Brand>> GetAllAsync() => await _context.Brands.AsNoTracking().ToListAsync();

        public async Task<Brand?> GetByIdAsync(int id) => await _context.Brands.FindAsync(id);

        public void Update(Brand brand) => _context.Brands.Update(brand);
    }
}
