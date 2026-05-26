namespace PJATK_APBD_Cw8_s34434.DTOs;

public record BedAssigmentDto
( 
    int id ,
    DateTime from  ,
    DateTime? to ,
    BedDto bed
);