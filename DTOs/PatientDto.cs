using PJATK_APBD_Cw8_s34434.Models;

namespace PJATK_APBD_Cw8_s34434.DTOs;

public record PatientDto
(
    string Pesel,
    string FirstName,
    string LastName,
    int Age,
    bool Sex,
    List<AdmissionDto> admissions,
    List<BedAssigmentDto> bedAssigments

);