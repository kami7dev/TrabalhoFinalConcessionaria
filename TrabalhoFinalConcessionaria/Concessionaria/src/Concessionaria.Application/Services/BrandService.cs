using Concessionaria.Application.DTOs;
using Concessionaria.Application.Interfaces;
using Concessionaria.Domain.Entities;
using Concessionaria.Infrastructure.Repositories;
using Concessionaria.Infrastructure.Data;
using Mapster;

namespace Concessionaria.Application.Services
{
    public class BrandService : IBrandService
    {
        private readonly IBrandRepository _brandRepository;
        private readonly ConcessionariaDbContext _context;

        public BrandService(IBrandRepository brandRepository, ConcessionariaDbContext context)
        {
            _brandRepository = brandRepository;
            _context = context;
        }

        public async Task<IEnumerable<BrandDto>> GetAllAsync()
        {
            var brands = await _brandRepository.GetAllAsync();
            return brands.Adapt<List<BrandDto>>();
        }

        public async Task<BrandDto?> GetByIdAsync(int id)
        {
            var b = await _brandRepository.GetByIdAsync(id);
            return b?.Adapt<BrandDto>();
        }

        public async Task<BrandDto> CreateAsync(CreateBrandViewModel vm)
        {
            var entity = vm.Adapt<Brand>();
            await _brandRepository.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity.Adapt<BrandDto>();
        }

        public async Task<bool> UpdateAsync(int id, CreateBrandViewModel vm)
        {
            var existing = await _brandRepository.GetByIdAsync(id);
            if (existing == null) return false;

            vm.Adapt(existing);
            _brandRepository.Update(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _brandRepository.GetByIdAsync(id);
            if (existing == null) return false;

            _brandRepository.Delete(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
