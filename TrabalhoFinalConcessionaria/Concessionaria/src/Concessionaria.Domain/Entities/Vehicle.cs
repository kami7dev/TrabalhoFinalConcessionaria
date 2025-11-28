using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Concessionaria.Domain.Entities
{
    public class Vehicle
    {
        public int Id { get; set; }


        [Required]
        [StringLength(150)]
        public string Model { get; set; } = null!;


        [Required]
        [Range(1886, 2100)]
        public int Year { get; set; }


        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public int BrandId { get; set; }
        public Brand? Brand { get; set; }
    }
}