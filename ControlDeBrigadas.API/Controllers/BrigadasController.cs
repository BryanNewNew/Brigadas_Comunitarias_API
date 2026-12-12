using ControlDeBrigadas.API.Dtos.Brigadas;
using ControlDeBrigadas.API.Dtos.Common;
using ControlDeBrigadas.API.Services.Brigadas;
using Microsoft.AspNetCore.Mvc;

namespace ControlDeBrigadas.API.Controllers
{
    [ApiController]
    [Route("api/brigadas")]
    public class BrigadasController : ControllerBase
    {
        private readonly IBrigadaService _brigadaService;
        public BrigadasController(IBrigadaService brigadasService)
        {
            _brigadaService = brigadasService;
        }

        [HttpGet]
          public async Task<ActionResult<PageDto<ResponseDto<List<BrigadaListDto>>>>> GetAllBrigadasAsync(string SearchTerm = "", int CurrentPage = 1, int PageSize =10)
        {
            var respose = await _brigadaService.GetAllBrigadasAsync(SearchTerm, CurrentPage, PageSize);

            return StatusCode(respose.StatusCode, new ResponseDto<PageDto<List<BrigadaListDto>>>
            {
                StatusCode = respose.StatusCode,
                Status = respose.Status,
                Message = respose.Message,
                Data = respose.Data
            });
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