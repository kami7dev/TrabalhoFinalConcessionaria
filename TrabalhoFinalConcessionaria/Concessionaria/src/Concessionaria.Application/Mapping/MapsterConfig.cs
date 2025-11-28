using Concessionaria.Application.DTOs;
using Concessionaria.Domain.Entities;
using Mapster;

namespace Concessionaria.Application.Mapping
{
    public static class MapsterConfig
    {
        public static void RegisterMappings()
        {
            TypeAdapterConfig<Vehicle, VehicleDto>.NewConfig()
                .Map(dest => dest.BrandName, src => src.Brand != null ? src.Brand.Name : "")
                .Map(dest => dest.BrandId, src => src.BrandId)
                .Map(dest => dest.Model, src => src.Model)
                .Map(dest => dest.Year, src => src.Year)
                .Map(dest => dest.Price, src => src.Price);

            TypeAdapterConfig<CreateVehicleViewModel, Vehicle>.NewConfig()
                .Map(dest => dest.Model, src => src.Model)
                .Map(dest => dest.Year, src => src.Year)
                .Map(dest => dest.Price, src => src.Price)
                .Map(dest => dest.BrandId, src => src.BrandId);

            TypeAdapterConfig<CreateBrandViewModel, Brand>.NewConfig()
                .Map(dest => dest.Name, src => src.Name);

            TypeAdapterConfig<Brand, BrandDto>.NewConfig()
                .Map(dest => dest.Name, src => src.Name);
        }
    }
}
