using ControlDeBrigadas.API.Dtos.Common;
using ControlDeBrigadas.API.Dtos.Members;

namespace ControlDeBrigadas.API.Services.Members
{
    public class MembersService : IMembersService
    {
         public async Task<PageDto<ResponseDto<MembersListDto>>> GetAllMembersAsync(int CurrentPage, int PageSize)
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