using HospitalAppointmentSystem.DTOs.Patient;
using HospitalAppointmentSystem.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HospitalAppointmentSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;

    public PatientsController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    [HttpGet("me")]
    [Authorize(Roles = "Patient")]
    public async Task<IActionResult> GetMyProfile()
    {
        var userId = GetUserId();

        var patient = await _patientService.GetMyProfileAsync(userId);

        if (patient == null)
        {
            return NotFound(new { message = "Patient profile not found." });
        }

        return Ok(patient);
    }

    [HttpPut("me")]
    [Authorize(Roles = "Patient")]
    public async Task<IActionResult> UpdateMyProfile(UpdatePatientDto dto)
    {
        try
        {
            var userId = GetUserId();

            var patient = await _patientService.UpdateMyProfileAsync(
                userId,
                dto);

            if (patient == null)
            {
                return NotFound(new { message = "Patient profile not found." });
            }

            return Ok(patient);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllPatients()
    {
        var patients = await _patientService.GetAllAsync();

        return Ok(patients);
    }

    [HttpGet("{patientId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetPatientById(int patientId)
    {
        var patient = await _patientService.GetByIdAsync(patientId);

        if (patient == null)
        {
            return NotFound(new { message = "Patient not found." });
        }

        return Ok(patient);
    }

    private int GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return int.Parse(userId!);
    }
}