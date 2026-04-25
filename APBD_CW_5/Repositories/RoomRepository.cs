using APBD_CW_5.Data;
using APBD_CW_5.Models;

namespace APBD_CW_5.Repositories;

public class RoomRepository : IRoomRepository
{
    public IEnumerable<Room> GetAll()
    {
        return AppData.Rooms;
    }

    public Room? GetById(int id)
    {
        return AppData.Rooms.FirstOrDefault(r => r.Id == id);
    }

    public IEnumerable<Room> GetByBuildingCode(string buildingCode)
    {
        return AppData.Rooms.Where(r => r.BuildingCode == buildingCode);
    }

    public IEnumerable<Room> GetFiltered(int? minCapacity, bool? hasProjector, bool? activeOnly)
    {
        var query = AppData.Rooms.AsEnumerable();

        if (minCapacity.HasValue)
        {
            query = query.Where(r => r.Capacity >= minCapacity.Value);
        }

        if (hasProjector.HasValue)
        {
            query = query.Where(r => r.HasProjector == hasProjector.Value);
        }

        if (activeOnly.HasValue)
        {
            query = query.Where(r => r.IsActive == activeOnly.Value);
        }

        return query;
    }

    public Room Add(Room room)
    {
        room.Id = AppData.NextRoomId();
        AppData.Rooms.Add(room);
        return room;
    }

    public Room? Update(int id, Room room)
    {
        var existingRoom = AppData.Rooms.FirstOrDefault(r => r.Id == id);
        if (existingRoom == null) return null;

        existingRoom.Name = room.Name;
        existingRoom.BuildingCode = room.BuildingCode;
        existingRoom.Floor = room.Floor;
        existingRoom.Capacity = room.Capacity;
        existingRoom.HasProjector = room.HasProjector;
        existingRoom.IsActive = room.IsActive;

        return existingRoom;
    }

    public bool Delete(int id)
    {
        var existingRoom = AppData.Rooms.FirstOrDefault(r => r.Id == id);
        if (existingRoom == null) return false;

        AppData.Rooms.Remove(existingRoom);
        return true;
    }
}