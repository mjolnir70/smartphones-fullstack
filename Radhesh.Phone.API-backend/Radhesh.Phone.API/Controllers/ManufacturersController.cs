using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Radhesh.Phone.API.Database;
using Radhesh.Phone.API.Models;
using Radhesh.Phone.API.Repository;

namespace Radhesh.Phone.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManufacturersController : ControllerBase
    {
        IManufacturerRepository manufacturerRepository;

        public ManufacturersController(IManufacturerRepository manufacturerRepository)
        {
            this.manufacturerRepository = manufacturerRepository;
        }

        [HttpGet]
        [Authorize]
        public IActionResult GetManufacturers()
        {
            return Ok(manufacturerRepository.GetManufacturers());
        }

        [HttpGet("{id}")]
        [Authorize]
        public IActionResult GetManufacturer(int id)
        {
            var manufacturer = manufacturerRepository.GetManufacturer(id);
            if(manufacturer != null)
            {
                return Ok(manufacturer);
            }
            return NotFound($"Manufacturer with ID = {id} does not exist");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult CreateManufacturer(Manufacturer manufacturer)
        {
            manufacturerRepository.AddManufacturer(manufacturer);
            //return Ok("Manufacturer added successfully");
            return CreatedAtAction(nameof(GetManufacturer), new { id = manufacturer.Id }, manufacturer);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateManufacturer(int id, Manufacturer manufacturer)
        {
            bool isUpdated = manufacturerRepository.UpdateManufacturer(id, manufacturer);
            if (isUpdated)
            {
                return Ok($"Manufacturer with ID = {id} updated successfully");
            }
            return NotFound($"Manufacturer with ID = {id} does not exist");
        }

        /*
        [HttpDelete("{id}")]
        [Authorize]
        public IActionResult DeleteManufacturer(int id)
        {
            bool isDeleted = manufacturerRepository.DeleteManufacturer(id);
            if (isDeleted)
            {
                return Ok($"Manufacturer with ID = {id} deleted successfully");
            }
            return NotFound($"Manufacturer with ID = {id} does not exist");
        }
        */
    }
}
