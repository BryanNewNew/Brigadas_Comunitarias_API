using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ControlDeBrigadas.API.Dtos.Common
{
    public class ResponseDto<T>
    {
        [Required]
        [JsonIgnore]
        public int StatusCode { get; set; }
        [Required]
        public bool Status { get; set; }
        [Required]
        public string? Message { get; set; }

        public T? Data { get; set; }
        
    }
}