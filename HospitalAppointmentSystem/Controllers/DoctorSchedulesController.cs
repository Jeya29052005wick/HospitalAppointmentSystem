using HospitalAppointmentSystem.DTOs.Schedule;
using HospitalAppointmentSystem.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalAppointmentSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class DoctorSchedulesController : ControllerBase
{
    private readonly IDoctorScheduleService _scheduleService;

    public DoctorSchedulesController(
        IDoctorScheduleService scheduleService)
    {
        _scheduleService = scheduleService;
    }

    [HttpGet("doctor/{doctorId:int}")]
    public async Task<IActionResult> GetByDoctorId(int doctorId)
    {
        try
        {
            var schedules = await _scheduleService.GetByDoctorIdAsync(doctorId);

            return Ok(schedules);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var schedule = await _scheduleService.GetByIdAsync(id);

            if (schedule == null)
                return NotFound(new { message = "Schedule not found." });

            return Ok(schedule);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateDoctorScheduleDto dto)
    {
        try
        {
            var schedule = await _scheduleService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = schedule.DoctorScheduleId },
                schedule);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] CreateDoctorScheduleDto dto)
    {
        try
        {
            var updated = await _scheduleService.UpdateAsync(id, dto);

            if (!updated)
                return NotFound(new { message = "Schedule not found." });

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPatch("{id:int}/availability")]
    public async Task<IActionResult> SetAvailability(
        int id,
        [FromQuery] bool isAvailable)
    {
        try
        {
            var updated = await _scheduleService.SetAvailabilityAsync(
                id,
                isAvailable);

            if (!updated)
                return NotFound(new { message = "Schedule not found." });

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}