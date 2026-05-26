namespace PJATK_APBD_Cw8_s34434.DTOs;

public record AdmissionDto
(
     int id ,
    DateTime AdmissionDate,
    DateTime? dischargeDate,
    WardDto ward
);