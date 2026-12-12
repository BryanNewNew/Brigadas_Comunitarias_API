using ControlDeBrigadas.API.Dtos.Common;
using ControlDeBrigadas.API.Dtos.Members;
using Microsoft.AspNetCore.Mvc;

namespace ControlDeBrigadas.API.Controllers
{
    [ApiController]
    [Route("api/members")]
    public class MembersController
    {
        [HttpGet]
         public async Task<ActionResult<PageDto<ResponseDto<MembersListDto>>>> GetAllMembersAsync(int CurrentPage, int PageSize)
        {
            throw new NotImplementedException();
        }

        [HttpGet("{Id}")]
        public async Task<ActionResult<ResponseDto<MembersByIdDto>>> GetMemberByIdAsync(int Id)
        {
            throw new NotImplementedException();
        }

        [HttpPost]
         public async Task<ActionResult<ResponseDto<MembersActionResponseDto>>> CreateMemberAsync(MembersCreateDto memberCreateDto)
        {
            throw new NotImplementedException();
        }
        
        [HttpPut("{Id}")]
         public async Task<ActionResult<ResponseDto<MembersActionResponseDto>>> EditMemberAsync(int Id, MembersEditDto memberEditDto)
        {
            throw new NotImplementedException();
        }

        [HttpDelete("{Id}")]    
        public Task<ActionResult<ResponseDto<MembersActionResponseDto>>> DeleteMemberAsync(int Id)
        {
            throw new NotImplementedException();
        }
    }
}