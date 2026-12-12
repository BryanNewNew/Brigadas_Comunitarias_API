using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ControlDeBrigadas.API.Enums;

namespace ControlDeBrigadas.API.Entities
{
    [Table("Members")]
    public class MembersEntity : BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string? Name { get; set; }

        [Required]
        [MaxLength(20)]
        public string? DNI { get; set; }

        [Required]
        [MaxLength(10)]
        public int PhoneNumber { get; set; }

        [Required]
        public MemberType MemberType { get; set; }

    }
}