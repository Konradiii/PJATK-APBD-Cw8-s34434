using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw8_s34434.DTOs;
using PJATK_APBD_Cw8_s34434.Infrastructure;
using PJATK_APBD_Cw8_s34434.Models;

namespace PJATK_APBD_Cw8_s34434.Services;

public class HospitalService(HospitalContext ctx) : IHospitalService
{
    public async Task<List<PatientDto>> GetAllPatientsAsync(string? firstName, string? lastName, CancellationToken ct)
    {

        return await ctx.Patients
            .Where(p => firstName == null || p.FirstName.Contains(firstName))
            .Where(p => lastName == null || p.LastName.Contains(lastName))
            .Select(e => new PatientDto(
                e.Pesel,
                e.FirstName,
                e.LastName,
                e.Age,
                e.Sex,
                e.Admissions.Select(a => new AdmissionDto(
                    a.Id,
                    a.AdmissionDate,
                    a.DischargeDate,
                    new WardDto(
                        a.Ward.Id,
                        a.Ward.Name,
                        a.Ward.Description)
                )).ToList(),
                e.BedAssignments.Select(b => new BedAssigmentDto(
                        b.Id,
                        b.From,
                        b.To,
                        new BedDto(
                            b.Bed.Id,
                            new BedTypeDto(
                                b.Bed.BedType.Id,
                                b.Bed.BedType.Name,
                                b.Bed.BedType.Description
                            ),
                            new RoomDto(
                                b.Bed.Room.Id,
                                b.Bed.Room.HasTv,
                                new WardDto(
                                    b.Bed.Room.Ward.Id,
                                    b.Bed.Room.Ward.Name,
                                    b.Bed.Room.Ward.Description)
                            )
                        )
                    ))
                    .ToList()
            )).ToListAsync(ct);
    }
}
