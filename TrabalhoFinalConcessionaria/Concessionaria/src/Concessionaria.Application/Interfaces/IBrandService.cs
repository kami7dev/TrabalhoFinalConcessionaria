using Concessionaria.Application.DTOs;

namespace Concessionaria.Application.Interfaces
{
    public interface IBrandService
    {
        Task<IEnumerable<BrandDto>> GetAllAsync();
        Task<BrandDto?> GetByIdAsync(int id);
        Task<BrandDto> CreateAsync(CreateBrandViewModel vm);
        Task<bool> UpdateAsync(int id, CreateBrandViewModel vm);
        Task<bool> DeleteAsync(int id);
    }
}
