using APBD_CW_5.Models;
using APBD_CW_5.Models.DTOs;

namespace APBD_CW_5.Services;

public interface IReservationService
{
    IEnumerable<Reservation> GetAll();
    Reservation GetById(int id);
    IEnumerable<Reservation> GetFiltered(DateOnly? date, ReservationStatus? status, int? roomId);
    Reservation Create(CreateReservationDto dto);
    Reservation Update(int id, UpdateReservationDto dto);
    void Delete(int id);
}