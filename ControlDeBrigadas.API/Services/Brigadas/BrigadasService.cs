using ControlDeBrigadas.API.Database;
using ControlDeBrigadas.API.Dtos.Brigadas;
using ControlDeBrigadas.API.Dtos.Common;

namespace ControlDeBrigadas.API.Services.Brigadas 
{
    public class BrigadasService : IBrigadaService
    {
        private readonly BrigadasDbContext _context;

        public int PAGE_SIZE_MIN;
        public int PAGE_SIZE_MAX;

        public BrigadasService(BrigadasDbContext context, IConfiguration configuration)
        {
            _context = context;
            PAGE_SIZE_MIN = configuration.GetValue<int>("PageSize");
            PAGE_SIZE_MAX = configuration.GetValue<int>("PageSizeMax");

            
        }
          public async Task<PageDto<ResponseDto<BrigadaListDto>>> GetAllBrigadasAsync(int CurrentPage, int PageSize)
        {
            throw new NotImplementedException();
        }

            public async Task<ResponseDto<BrigadaByIdDto>> GetBrigadaByIdAsync(int Id)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseDto<BrigadaActionResponseDto>> CreateBrigadaAsync(BrigadaCreateDto brigadaCreateDto)
        {
            throw new NotImplementedException();
        }

         public async Task<ResponseDto<BrigadaActionResponseDto>> EditBrigadaAsync(int Id, BrigadaEditDto brigadaEditDto)
        {
            throw new NotImplementedException();
        }

        public async Task<ResponseDto<BrigadaActionResponseDto>> DeleteBrigadaAsync(int Id)
        {
            throw new NotImplementedException();
        }
    }
}