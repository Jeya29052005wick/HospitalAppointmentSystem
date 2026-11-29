
using Microsoft.AspNetCore.Mvc;
using HospitalAppointmentSystem.DTOs.Appointment;
using HospitalAppointmentSystem.Interfaces.Services;

namespace HospitalAppointmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _service;

        public AppointmentsController(IAppointmentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var appointments = await _service.GetAllAsync();

            return Ok(appointments);
        }

        [HttpGet("{appointmentId}")]
        public async Task<IActionResult> GetById(int appointmentId)
        {
            var appointment = await _service.GetByIdAsync(appointmentId);

            if (appointment == null)
            {
                return NotFound(new
                {
                    message = "Appointment not found."
                });
            }

            return Ok(appointment);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateAppointmentDto dto)
        {
            try
            {
                var appointment = await _service.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { appointmentId = appointment.AppointmentId },
                    appointment);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{appointmentId}")]
        public async Task<IActionResult> Update(
            int appointmentId,
            [FromBody] CreateAppointmentDto dto)
        {
            try
            {
                var appointment =
                    await _service.UpdateAsync(appointmentId, dto);

                if (appointment == null)
                {
                    return NotFound(new
                    {
                        message = "Appointment not found."
                    });
                }

                return Ok(appointment);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{appointmentId}")]
        public async Task<IActionResult> Delete(int appointmentId)
        {
            var result = await _service.DeleteAsync(appointmentId);

            if (!result)
            {
                return NotFound(new
                {
                    message = "Appointment not found."
                });
            }

            return Ok(new
            {
                message = "Appointment deleted successfully."
            });
        }
    }
}
