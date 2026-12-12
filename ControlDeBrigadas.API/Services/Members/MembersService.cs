using ControlDeBrigadas.API.Dtos.Common;
using ControlDeBrigadas.API.Dtos.Members;

namespace ControlDeBrigadas.API.Services.Members
{
    public class MembersService : IMembersService
    {
         public async Task<ResponseDto<PageDto<List<MembersListDto>>>> GetAllMembersAsync(string SearchTerm = "", int CurrentPage = 1, int PageSize =10)
        {
            throw new NotImplementedException();
        }

        public async Task<ResponseDto<MembersByIdDto>> GetMemberByIdAsync(int Id)
        {
            throw new NotImplementedException();
        }

        public async Task<ResponseDto<MembersActionResponseDto>> CreateMemberAsync(MembersCreateDto memberCreateDto)
        {
            throw new NotImplementedException();
        }

                public async Task<ResponseDto<MembersActionResponseDto>> EditMemberAsync(int Id, MembersEditDto memberEditDto)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseDto<MembersActionResponseDto>> DeleteMemberAsync(int Id)
        {
            throw new NotImplementedException();
        }
    }
}