using ControlDeBrigadas.API.Constants.HttpConstants;
using ControlDeBrigadas.API.Constants.MessageConstants;
using ControlDeBrigadas.API.Database;
using ControlDeBrigadas.API.Dtos.Brigadas;
using ControlDeBrigadas.API.Dtos.Common;
using ControlDeBrigadas.API.Entities;
using ControlDeBrigadas.API.Mappers;
using Microsoft.EntityFrameworkCore;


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
            //TODO :configuration.GetValue("PAGE_SIZE_MIN", 10) busca en la configuración la clave "PAGE_SIZE_MIN" y trata de convertir su valor a int.
            //Si la clave existe y tiene un número válido (como 10 en tu JSON), usa ese valor.
            //Si no existe la clave, está vacía o no se puede convertir a int, en lugar de fallar o devolverte 0 a ciegas, usa 10 (o 100 en PAGE_SIZE_MAX).
            PAGE_SIZE_MIN = configuration.GetValue<int>("PAGE_SIZE_MIN", 10);
            PAGE_SIZE_MAX = configuration.GetValue<int>("PAGE_SIZE_MAX", 100);

            
        }
          public async Task<ResponseDto<PageDto<List<BrigadaListDto>>>> GetAllBrigadasAsync(string SearchTerm = "", int CurrentPage = 1, int PageSize =10)
        {
            CurrentPage = CurrentPage > 0 ? Math.Abs(CurrentPage) : 1; // Asegurarse de que CurrentPage sea positivo
            PageSize = Math.Abs(PageSize); // Asegurarse de que PageSize sea positivo

            //TODO : Operador ternario para validar PageSize
            PageSize = PageSize <= 0 ? PAGE_SIZE_MIN : PageSize;
            PageSize = PageSize > PAGE_SIZE_MAX ? PAGE_SIZE_MAX : PageSize;

            //TODO : Calcular el índice de inicio para la paginación es decir calcula cuantos items debe saltarse para llegar a la página actual. Por ejemplo, si estás en la página 3 y cada página tiene 10 elementos, entonces debes saltarte los primeros 20 elementos (2 páginas completas) 
            int StartIndex = (CurrentPage - 1) * PageSize;

            IQueryable<BrigadaEntity> brigadasQuery = _context.Brigadas;

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                brigadasQuery = brigadasQuery.Where(b => (b.BrigadaType + "" + b.Active + "" + b.Description).Contains(SearchTerm));
            }

            int TotalItems = await brigadasQuery.CountAsync();

             var brigadaEntity = await brigadasQuery
                .OrderBy(b => b.BrigadaType)
                .Skip(StartIndex)
                .Take(PageSize)
                .ToListAsync();

            return new ResponseDto<PageDto<List<BrigadaListDto>>>
            {
                StatusCode = HttpConstants.Ok,
                Status = true,
                Message = MessageConstants.Ok,
                Data = new PageDto<List<BrigadaListDto>>
                {
                    CurrentPage = CurrentPage,
                    //*Redondea hacia arriba
                    TotalPages = (int)Math.Ceiling((double)TotalItems / PageSize),
                    HasNextPage = CurrentPage < (int)Math.Ceiling((double)TotalItems / PageSize),
                    HasPreviousPage = CurrentPage > 1,
                    PageSize = PageSize,
                    TotalItems = TotalItems,
                    Items = MappersEntitiesAndDtos.ListEntityToListDto(brigadaEntity)
                }


                
            };
            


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