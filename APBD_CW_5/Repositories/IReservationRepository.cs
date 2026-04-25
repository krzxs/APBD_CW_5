using APBD_CW_5.Models;

namespace APBD_CW_5.Repositories;

public interface IReservationRepository
{
    IEnumerable<Reservation> GetAll();
    Reservation? GetById(int id);
    IEnumerable<Reservation> GetByRoomId(int id);
    IEnumerable<Reservation> GetFiltered(DateOnly? date, ReservationStatus? status, int? roomId);
    Reservation Add(Reservation reservation);
    Reservation? Update(int id, Reservation reservation);
    bool Delete(int id);
}