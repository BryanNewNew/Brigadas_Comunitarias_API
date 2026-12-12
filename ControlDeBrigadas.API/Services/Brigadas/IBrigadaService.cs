using ControlDeBrigadas.API.Dtos.Brigadas;
using ControlDeBrigadas.API.Dtos.Common;


namespace ControlDeBrigadas.API.Services.Brigadas
{
    public interface IBrigadaService
    {
        Task<PageDto<ResponseDto<BrigadaListDto>>> GetAllBrigadasAsync(int CurrentPage, int PageSize);
        Task<ResponseDto<BrigadaByIdDto>> GetBrigadaByIdAsync(int Id);
        //TODO : Implementar los métodos de creación, edición y eliminación de brigadas con action responses debido a que se requiere un response con información adicional sobre la acción realizada.
        Task<ResponseDto<BrigadaActionResponseDto>> CreateBrigadaAsync(BrigadaCreateDto brigadaCreateDto);
        Task<ResponseDto<BrigadaActionResponseDto>> EditBrigadaAsync(int Id, BrigadaEditDto brigadaEditDto);
        Task<ResponseDto<BrigadaActionResponseDto>> DeleteBrigadaAsync(int Id);
    }
}