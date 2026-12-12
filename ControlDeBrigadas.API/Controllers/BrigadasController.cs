using ControlDeBrigadas.API.Dtos.Brigadas;
using ControlDeBrigadas.API.Dtos.Common;
using Microsoft.AspNetCore.Mvc;

namespace ControlDeBrigadas.API.Controllers
{
    [ApiController]
    [Route("api/brigadas")]
    public class BrigadasController : ControllerBase
    {
        [HttpGet]
          public async Task<ActionResult<PageDto<ResponseDto<BrigadaListDto>>>> GetAllBrigadasAsync(int CurrentPage, int PageSize)
        {
            throw new NotImplementedException();
        }

        [HttpGet("{Id}")]
            public async Task<ActionResult<ResponseDto<BrigadaByIdDto>>> GetBrigadaByIdAsync(int Id)
        {
            throw new NotImplementedException();
        }
        
        [HttpPost]
        public async Task<ActionResult<ResponseDto<BrigadaActionResponseDto>>> CreateBrigadaAsync(BrigadaCreateDto brigadaCreateDto)
        {
            throw new NotImplementedException();
        }

        [HttpPut("{Id}")]
         public async Task<ActionResult<ResponseDto<BrigadaActionResponseDto>>> EditBrigadaAsync(int Id, BrigadaEditDto brigadaEditDto)
        {
            throw new NotImplementedException();
        }

        [HttpDelete("{Id}")]
        public async Task<ActionResult<ResponseDto<BrigadaActionResponseDto>>> DeleteBrigadaAsync(int Id)
        {
            throw new NotImplementedException();
        }
    }
}