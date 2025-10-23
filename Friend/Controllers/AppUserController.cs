using System.Globalization;
using Friend.Data;
using Friend.Entities;
using Friend.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace Friend.Controllers
{
    [Authorize]
    public class AppUserController(IMemberRepository memberRepository) : BaseApiController
    {

        [HttpGet] // http://localhost:5170/api/appuser
        public async Task<ActionResult<IReadOnlyList<Member>>> GetMembers()
        {
            return Ok(await memberRepository.GetMembersAsync());
        }

        [HttpGet("{id}")] // http://localhost:5170/api/appuser/{id}
        public async Task<ActionResult<Member>> GetUser(string id)
        {
            var user = await memberRepository.GetMemberByIdAsync(id);
            if (user == null) return NotFound();
            return user;
        }

        [HttpGet("{id}/photos")]
        public async Task<ActionResult<IReadOnlyList<Photo>>> GetMemberPhotos(string id)
        {
            return Ok(await memberRepository.GetPhotosForMemberAsync(id));
        }
    }
}


// microsoft.aspnetcore.authentication.jwtbearer