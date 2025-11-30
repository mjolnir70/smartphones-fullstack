using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Radhesh.Phone.API.DTO;
using Radhesh.Phone.API.Models;
using Radhesh.Phone.API.Repository;

namespace Radhesh.Phone.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SmartphonesController : ControllerBase
    {
        ISmartphoneRepository smartphoneRepository;

        public SmartphonesController(ISmartphoneRepository smartphoneRepository)
        {
            this.smartphoneRepository = smartphoneRepository;
        }

        [HttpGet]
        //[Authorize(Roles = "Admin")]
        public IActionResult GetAllSmartphones()
        {
            return Ok(smartphoneRepository.GetAllSmartphones());
        }

        [HttpGet("{id}")]
        [Authorize]
        public IActionResult GetSmartphone(int id)
        {
            var smartphone = smartphoneRepository.GetSmartphone(id);
            if(smartphone != null)
            {
                return Ok(smartphone);
            }
            return NotFound($"Smartphone with ID = {id} does not exist");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult CreateSmartphone(Smartphone smartphone)
        {
            if (smartphone.Price <= 0)
            {
                return BadRequest("Price must be greater than 0");
            }
            smartphoneRepository.AddSmartPhone(smartphone);
            return CreatedAtAction(nameof(GetSmartphone), new {id = smartphone.Id}, smartphone);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteSmartphone(int id)
        {
            bool isDeleted = smartphoneRepository.DeleteSmartphone(id);
            if(isDeleted)
            {
                return Ok($"Smartphone with ID = {id} deleted successfully");
            }
            return NotFound($"Smartphone with ID = {id} not found");
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateSmartphone(int id, [FromBody]Smartphone phone)
        {
            if (phone.Price <= 0)
            {
                return BadRequest("Price must be greater than 0");
            }
            bool isUpdated = smartphoneRepository.UpdateSmartphone(id, phone);
            if (isUpdated)
            {
                return Ok($"Smartphone with ID = {id} updated successfully");
            }
            return NotFound($"Smartphone with ID = {id} does not exist");
        }

        
        [HttpGet("search")]
        [Authorize]
        public IActionResult Search([FromQuery] SearchDTO searchBody)   
        {
            var result = smartphoneRepository.Search(searchBody);
            if (!result.IsNullOrEmpty())
            {
                return Ok(result);
            }
            return NotFound("No records found");
        }
    }
}
