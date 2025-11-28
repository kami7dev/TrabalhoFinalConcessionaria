using System.ComponentModel.DataAnnotations;


namespace Concessionaria.Application.DTOs
{
    public class CreateVehicleViewModel
    {
        [Required]
        [StringLength(150)]
        public string Model { get; set; } = null!;


        [Required]
        [Range(1886, 2100)]
        public int Year { get; set; }


        [Required]
        [Range(0.01, 1000000000)]
        public decimal Price { get; set; }


        [Required]
        public int BrandId { get; set; }

        [YearNotInFuture]
        [Range(1886, 2100)]
        public int Year { get; set; }

        [PositivePrice]
        [Range(0.01, 1000000000)]
        public decimal Price { get; set; }

    }
}