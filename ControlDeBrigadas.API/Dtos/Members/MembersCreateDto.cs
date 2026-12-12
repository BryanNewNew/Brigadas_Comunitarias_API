using System.ComponentModel.DataAnnotations;
using ControlDeBrigadas.API.Enums;

namespace ControlDeBrigadas.API.Dtos.Members
{
    public class MembersCreateDto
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