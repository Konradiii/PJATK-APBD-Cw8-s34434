using PJATK_APBD_Cw8_s34434.DTOs;

namespace PJATK_APBD_Cw8_s34434.Services;

public interface IHospitalService
{ 
    Task<List<PatientDto>> GetAllPatientsAsync(string? firstName, string? lastName, CancellationToken ct);
    Task CreatePatientBed(string pesel, PatientBedCreateDto dto, CancellationToken ct);
}