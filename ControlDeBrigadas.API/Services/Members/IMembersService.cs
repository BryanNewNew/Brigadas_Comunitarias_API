using ControlDeBrigadas.API.Dtos.Common;
using ControlDeBrigadas.API.Dtos.Members;

namespace ControlDeBrigadas.API.Services.Members
{
    public interface IMembersService
    {
        Task<ResponseDto<PageDto<List<MembersListDto>>>> GetAllMembersAsync(string SearchTerm = "", int CurrentPage = 1, int PageSize =10);
       
        Task<ResponseDto<MembersByIdDto>> GetMemberByIdAsync(int Id);
        //TODO : Implementar los métodos de creación, edición y eliminación de brigadas con action responses debido a que se requiere un response con información adicional sobre la acción realizada.
        Task<ResponseDto<MembersActionResponseDto>> CreateMemberAsync(MembersCreateDto memberCreateDto);
        Task<ResponseDto<MembersActionResponseDto>> EditMemberAsync(int Id, MembersEditDto memberEditDto);
        Task<ResponseDto<MembersActionResponseDto>> DeleteMemberAsync(int Id);
    }
}