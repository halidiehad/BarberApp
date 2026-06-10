using BarberApp.API.DTOs;
using BarberApp.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BarbersController : ControllerBase
    {
        private readonly BarberService _barberService;

        public BarbersController(BarberService barberService)
        {
            _barberService = barberService;
        }

        // GET all barbers - public
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var barbers = await _barberService.GetAllAsync();
            return Ok(barbers);
        }

        // GET barber by id - public
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var barber = await _barberService.GetByIdAsync(id);
            if (barber == null) return NotFound();
            return Ok(barber);
        }

        // POST create barber - Admin only
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateBarberDTO dto)
        {
            var barber = await _barberService.CreateAsync(dto);
            return Ok(barber);
        }

        // DELETE barber - Admin only
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _barberService.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
