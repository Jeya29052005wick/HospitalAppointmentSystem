using HospitalAppointmentSystem.DTOs.Doctor;
using HospitalAppointmentSystem.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalAppointmentSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService _doctorService;

    public DoctorsController(IDoctorService doctorService)
    {
        _doctorService = doctorService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var doctors = await _doctorService.GetAllAsync();

        return Ok(doctors);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var doctor = await _doctorService.GetByIdAsync(id);

        if (doctor == null)
            return NotFound(new { message = "Doctor not found." });

        return Ok(doctor);
    }

    [HttpGet("user/{userId:int}")]
    public async Task<IActionResult> GetByUserId(int userId)
    {
        var doctor = await _doctorService.GetByUserIdAsync(userId);

        if (doctor == null)
            return NotFound(new { message = "Doctor not found for this user." });

        return Ok(doctor);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string term)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return BadRequest(new
            {
                message = "Please provide a search term."
            });
        }

        var doctors = await _doctorService.SearchAsync(term);

        return Ok(doctors);
    }

    [HttpGet("department/{departmentId:int}")]
    public async Task<IActionResult> GetByDepartment(int departmentId)
    {
        if (departmentId <= 0)
            return BadRequest(new { message = "Invalid department ID." });

        var doctors = await _doctorService.GetByDepartmentAsync(departmentId);

        return Ok(doctors);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDoctorDto dto)
    {
        try
        {
            var doctor = await _doctorService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = doctor.DoctorId },
                doctor);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] CreateDoctorDto dto)
    {
        try
        {
            var updated = await _doctorService.UpdateAsync(id, dto);

            if (!updated)
                return NotFound(new { message = "Doctor not found." });

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{id:int}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        var updated = await _doctorService.SetActiveAsync(id, true);

        if (!updated)
            return NotFound(new { message = "Doctor not found." });

        return NoContent();
    }

    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var updated = await _doctorService.SetActiveAsync(id, false);

        if (!updated)
            return NotFound(new { message = "Doctor not found." });

        return NoContent();
    }
}