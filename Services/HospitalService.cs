using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw8_s34434.DTOs;
using PJATK_APBD_Cw8_s34434.Exceptions;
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

    public async Task CreatePatientBed(string pesel, PatientBedCreateDto dto, CancellationToken ct)
    {
        //Sprawdzenie czy BedType istnieje
        var BedTypeExist = await ctx.BedTypes.AnyAsync(b=>b.Id == dto.bedTypeId, ct);
        
        if (!BedTypeExist)
            throw new NotFoundException("Nie istnieje taki bedType");
        
        //Sprawdzenie czy Uzytkownik istnieje
        
        var PacjentExist = await ctx.Patients.AnyAsync(p=> p.Pesel == pesel, ct);
        if (!PacjentExist)
            throw new NotFoundException("Nie istnieje taki Pacjent");
        
        //Sprawdzenie czy Ward istnieje 
        
        var wardExist = await ctx.Wards.AnyAsync(w => w.Id == dto.wardId, ct);
        if (!wardExist)
            throw new NotFoundException("Nie istnieje taki Ward");
        
        //Znajdz lozko 
        var GoodBed = await ctx.Beds
            .Where(b=>  b.BedType.Id ==  dto.bedTypeId)
            .Where(b=> b.Room.Ward.Id ==  dto.wardId)
            .Where(b => !b.BedAssignments.Any(ba =>
                ba.From < dto.to && (ba.To == null || ba.To > dto.from)
            ))
            .FirstOrDefaultAsync(ct);

        if (GoodBed == null)
        {
            throw new NotFoundException("Brak wolnego łóżka danego typu w podanym oddziale i okresie czasu");
        }

        var bedAssigment = new BedAssignment
        {
            PatientPesel = pesel,
            BedId = GoodBed.Id,
            From = dto.from,
            To = dto.to,
        };
        await ctx.BedAssignments.AddAsync(bedAssigment, ct);
        await ctx.SaveChangesAsync(ct);

    }
}
