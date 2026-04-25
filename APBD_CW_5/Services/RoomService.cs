using APBD_CW_5.Exceptions;
using APBD_CW_5.Models;
using APBD_CW_5.Models.DTOs;
using APBD_CW_5.Repositories;

namespace APBD_CW_5.Services;

public class RoomService(IRoomRepository roomRepository, IReservationRepository reservationRepository) : IRoomService
{
    public IEnumerable<Room> GetAll()
    {
        return roomRepository.GetAll();
    }

    public Room GetById(int id)
    {
        return roomRepository.GetById(id) ?? throw new NotFoundException("Room not found with id: " + id);
    }

    public IEnumerable<Room> GetByBuildingCode(string buildingCode)
    {
        return roomRepository.GetByBuildingCode(buildingCode);
    }

    public IEnumerable<Room> GetFiltered(int? minCapacity, bool? hasProjector, bool? activeOnly)
    {
        return roomRepository.GetFiltered(minCapacity, hasProjector, activeOnly);
    }

    public Room Create(CreateRoomDto dto)
    {
        var room = new Room
        {
            Name = dto.Name,
            BuildingCode = dto.BuildingCode,
            Floor = dto.Floor,
            Capacity = dto.Capacity,
            HasProjector = dto.HasProjector,
            IsActive = dto.IsActive
        };

        return roomRepository.Add(room);
    }

    public Room Update(int id, UpdateRoomDto dto)
    {
        var room = new Room
        {
            Name = dto.Name,
            BuildingCode = dto.BuildingCode,
            Floor = dto.Floor,
            Capacity = dto.Capacity,
            HasProjector = dto.HasProjector,
            IsActive = dto.IsActive
        };

        return roomRepository.Update(id, room) ?? throw new NotFoundException("Room not found with id: " + id);
    }

    public void Delete(int id)
    {
        var room = roomRepository.GetById(id) ?? throw new NotFoundException("Room not found with id: " + id);
        var now = DateOnly.FromDateTime(DateTime.Today);
        var hasFutureReservations = reservationRepository
            .GetByRoomId(room.Id)
            .Any(r => r.Date >= now && r.Status != ReservationStatus.Cancelled);

        if (hasFutureReservations)
        {
            throw new ConflictException("Room with id " + id + " already has future reservations");
        }

        roomRepository.Delete(id);
    }
}