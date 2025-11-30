using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Radhesh.Phone.API.DTO;

namespace Radhesh.Phone.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        readonly RoleManager<IdentityRole> _roleManager;

        public RolesController(RoleManager<IdentityRole> roleManager)
        {
            this._roleManager = roleManager;
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole([FromBody] RoleDTO roleDTO)
        {
            if (await _roleManager.RoleExistsAsync(roleDTO.RoleName))
                return BadRequest(new { Message = "Role already exists" });

            var result = await _roleManager.CreateAsync(new IdentityRole(roleDTO.RoleName));

            if (result.Succeeded)
                return Ok(new { Message = $"Role: {roleDTO.RoleName} created successfully" });

            return BadRequest(result.Errors);
        }
    }
}
