using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ControlDeBrigadas.API.Entities
{
    [Table("Brigadas")]
    public class BrigadaEntity : BaseEntity
    {
        [Required]
        [MaxLength(20)]
        public string? BrigadaType { get; set; }
        [Required]
        [MaxLength(100)]
        public string? Description { get; set; }
        [Required]
        public int  MembersCount { get; set; }
    }
}