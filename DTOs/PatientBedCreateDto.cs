namespace PJATK_APBD_Cw8_s34434.DTOs;

public record PatientBedCreateDto
(
    DateTime from,
    DateTime? to,
    int bedTypeId,
    int wardId
);