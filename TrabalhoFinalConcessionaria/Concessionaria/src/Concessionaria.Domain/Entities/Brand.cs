
using System.ComponentModel.DataAnnotations;
namespace Concessionaria.Domain.Entities
{
    public class Brand
    {
        public int Id { get; set; }


        [Required]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    }
}
