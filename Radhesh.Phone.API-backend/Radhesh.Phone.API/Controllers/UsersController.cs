using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Radhesh.Phone.API.DTO;

namespace Radhesh.Phone.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        readonly UserManager<IdentityUser> _userManager;

        public UsersController(UserManager<IdentityUser> userManager)
        {
            this._userManager = userManager;
        }

        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole(AssignRoleDTO assignRoleDTO)
        {
            var user = await _userManager.FindByEmailAsync(assignRoleDTO.Email);
            if (user == null)
            {
                return NotFound(new { Message = "user not found" });
            }

            var result = await _userManager.AddToRoleAsync(user, assignRoleDTO.Role);
            if (result.Succeeded)
                return Ok(new { Message = $"User {assignRoleDTO.Email} assigned role: {assignRoleDTO.Role}" });

            return BadRequest(result.Errors);
        }
    }
}
