using System.ComponentModel.DataAnnotations;

namespace Concessionaria.Application.DTOs
{
    public class CreateBrandViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = null!;
    }
}
