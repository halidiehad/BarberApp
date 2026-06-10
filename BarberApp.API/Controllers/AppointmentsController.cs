using BarberApp.API.DTOs;
using BarberApp.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BarberApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AppointmentsController : ControllerBase
    {
        private readonly AppointmentService _appointmentService;

        public AppointmentsController(AppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        // GET all - Admin only
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var appointments = await _appointmentService.GetAllAsync();
            return Ok(appointments);
        }

        // GET by id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var appointment = await _appointmentService.GetByIdAsync(id);
            if (appointment == null) return NotFound();
            return Ok(appointment);
        }

        // GET my appointments
        [HttpGet("my")]
        public async Task<IActionResult> GetMyAppointments()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var appointments = await _appointmentService.GetMyAppointmentsAsync(userId);
            return Ok(appointments);
        }

        // POST create
        [HttpPost]
        public async Task<IActionResult> Create(CreateAppointmentDTO dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var (result, error) = await _appointmentService.CreateAsync(dto, userId);
            if (error != null) return BadRequest(error);
            return Ok(result);
        }

        // PUT update
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateAppointmentDTO dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var role = User.FindFirstValue(ClaimTypes.Role)!;
            var (result, error) = await _appointmentService.UpdateAsync(id, dto, userId, role);
            if (error == "Unauthorized.") return Forbid();
            if (error != null) return BadRequest(error);
            return Ok(result);
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var role = User.FindFirstValue(ClaimTypes.Role)!;
            var (success, error) = await _appointmentService.DeleteAsync(id, userId, role);
            if (error == "Unauthorized.") return Forbid();
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
