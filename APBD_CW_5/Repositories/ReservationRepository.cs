using APBD_CW_5.Data;
using APBD_CW_5.Models;

namespace APBD_CW_5.Repositories;

public class ReservationRepository : IReservationRepository
{
    public IEnumerable<Reservation> GetAll()
    {
        return AppData.Reservations;
    }

    public Reservation? GetById(int id)
    {
        return AppData.Reservations.FirstOrDefault(r => r.Id == id);
    }

    public IEnumerable<Reservation> GetByRoomId(int id)
    {
        return AppData.Reservations.Where(r => r.RoomId == id);
    }

    public IEnumerable<Reservation> GetFiltered(DateOnly? date, ReservationStatus? status, int? roomId)
    {
        var query = AppData.Reservations.AsEnumerable();

        if (date.HasValue)
        {
            query = query.Where(r => r.Date == date);
        }

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status);
        }

        if (roomId.HasValue)
        {
            query = query.Where(r => r.RoomId == roomId);
        }

        return query;
    }

    public Reservation Add(Reservation reservation)
    {
        reservation.Id = AppData.NextReservationId();
        AppData.Reservations.Add(reservation);
        return reservation;
    }

    public Reservation? Update(int id, Reservation reservation)
    {
        var existingReservation = AppData.Reservations.FirstOrDefault(r => r.Id == id);
        if (existingReservation == null) return null;

        existingReservation.OrganizerName = reservation.OrganizerName;
        existingReservation.Topic = reservation.Topic;
        existingReservation.Date = reservation.Date;
        existingReservation.StartTime = reservation.StartTime;
        existingReservation.EndTime = reservation.EndTime;
        existingReservation.Status = reservation.Status;

        return existingReservation;
    }

    public bool Delete(int id)
    {
        var existingReservation = AppData.Reservations.FirstOrDefault(r => r.Id == id);
        if (existingReservation == null) return false;

        AppData.Reservations.Remove(existingReservation);
        return true;
    }
}