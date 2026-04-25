using APBD_CW_5.Exceptions;
using APBD_CW_5.Models;
using APBD_CW_5.Models.DTOs;
using APBD_CW_5.Repositories;

namespace APBD_CW_5.Services;

public class ReservationService(IReservationRepository reservationRepository, IRoomRepository roomRepository) : IReservationService
{
    public IEnumerable<Reservation> GetAll()
    {
        return reservationRepository.GetAll();
    }

    public Reservation GetById(int id)
    {
        return reservationRepository.GetById(id) ?? throw new NotFoundException("Reservation not found with id: " + id);
    }

    public IEnumerable<Reservation> GetFiltered(DateOnly? date, ReservationStatus? status, int? roomId)
    {
        return reservationRepository.GetFiltered(date, status, roomId);
    }

    public Reservation Create(CreateReservationDto dto)
    {
        var room = roomRepository.GetById(dto.RoomId) ?? throw new NotFoundException("Room not found with id: " + dto.RoomId);

        if (!room.IsActive)
        {
            throw new ConflictException("Room with id: " + dto.RoomId + " is not active");
        }

        CheckForOverlap(dto.RoomId, dto.Date, dto.StartTime, dto.EndTime, null);

        var reservation = new Reservation
        {
            RoomId = dto.RoomId,
            OrganizerName = dto.OrganizerName,
            Topic = dto.Topic,
            Date = dto.Date,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Status = dto.Status
        };

        return reservationRepository.Add(reservation);
    }

    public Reservation Update(int id, UpdateReservationDto dto)
    {
        var existing = reservationRepository.GetById(id) ?? throw new NotFoundException("Reservation not found with id: " + id);

        CheckForOverlap(existing.RoomId, dto.Date, dto.StartTime, dto.EndTime, id);

        var reservation = new Reservation
        {
            OrganizerName = dto.OrganizerName,
            Topic = dto.Topic,
            Date = dto.Date,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Status = dto.Status
        };

        return reservationRepository.Update(id, reservation)!;
    }

    public void Delete(int id)
    {
        GetById(id);
        reservationRepository.Delete(id);
    }

    private void CheckForOverlap(int roomId, DateOnly date, TimeSpan startTime, TimeSpan endTime, int? excludeId)
    {
        var hasConflict = reservationRepository
            .GetByRoomId(roomId)
            .Where(r => r.Date == date)
            .Where(r => r.Status != ReservationStatus.Cancelled)
            .Where(r => excludeId == null || r.Id != excludeId)
            .Any(r => startTime < r.EndTime && endTime > r.StartTime);

        if (hasConflict)
        {
            throw new ConflictException("Room with id: " + roomId + " already has a reservation that overlaps");
        }
    }
}