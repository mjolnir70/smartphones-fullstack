using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Radhesh.Phone.API.Models;
using Radhesh.Phone.API.Repository;

namespace Radhesh.Phone.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpecificationsController : ControllerBase
    {
        ISmartPhoneSpecRepository smartPhoneSpecRepository;

        public SpecificationsController(ISmartPhoneSpecRepository smartPhoneSpecRepository)
        {
            this.smartPhoneSpecRepository = smartPhoneSpecRepository;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult GetSpecs()
        {
            return Ok(smartPhoneSpecRepository.GetSpecifications());
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetSpec(int id)
        {
            var spec = smartPhoneSpecRepository.GetSpecification(id);
            if (spec != null)
            {
                return Ok(spec);
            }
            return NotFound($"Specification with ID = {id} does not exist");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult CreateSpec(SmartPhoneSpec spec)
        {
            smartPhoneSpecRepository.AddSpecification(spec);
            //return Ok("Manufacturer added successfully");
            return CreatedAtAction(nameof(GetSpec), new { id = spec.Id }, spec);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateSpec(int id, SmartPhoneSpec spec)
        {
            bool isUpdated = smartPhoneSpecRepository.UpdateSpecification(id, spec);
            if (isUpdated)
            {
                return Ok($"Specification with ID = {id} updated successfully");
            }
            return NotFound($"Specification with ID = {id} does not exist");
        }

        /*
        [HttpDelete("{id}")]
        [Authorize]
        public IActionResult DeleteSpec(int id)
        {
            bool isDeleted = smartPhoneSpecRepository.DeleteSpecification(id);
            if (isDeleted)
            {
                return Ok($"Specification with ID = {id} deleted successfully");
            }
            return NotFound($"Specification with ID = {id} does not exist");
        }
        */
    }
}
