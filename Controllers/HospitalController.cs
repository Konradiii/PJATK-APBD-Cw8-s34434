using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Internal;
using PJATK_APBD_Cw8_s34434.DTOs;
using PJATK_APBD_Cw8_s34434.Services;

namespace PJATK_APBD_Cw8_s34434.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HospitalController(IHospitalService services) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllPatientsAsync(string? firstName, string? lastName, CancellationToken ct)
    {

        var result = await services.GetAllPatientsAsync(firstName, lastName, ct);
        return Ok(result);
    }
    
    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> CreatePatientBed(
        string pesel,
        PatientBedCreateDto dto,
        CancellationToken ct)
    {
        await services.CreatePatientBed(pesel, dto, ct);
        return Created();
    }
    
}