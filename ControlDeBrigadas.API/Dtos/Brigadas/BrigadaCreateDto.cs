using System.ComponentModel.DataAnnotations;

namespace ControlDeBrigadas.API.Dtos.Brigadas
{
    public class BrigadaCreateDto
    {
        [Required]
        [MaxLength(20)]
        public string? BrigadaType { get; set; }
        [Required]
        [MaxLength(100)]
        public string? Description { get; set; }
    
    }
}