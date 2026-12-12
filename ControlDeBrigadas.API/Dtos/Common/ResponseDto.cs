using System.ComponentModel.DataAnnotations;

namespace ControlDeBrigadas.API.Dtos.Common
{
    public class ResponseDto<T>
    {
        [Required]
        public int StatusCode { get; set; }
        [Required]
        public bool Status { get; set; }
        [Required]
        public string? Message { get; set; }

        public T? Data { get; set; }
        
    }
}