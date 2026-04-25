using APBD_CW_5.Models;

namespace APBD_CW_5.Repositories;

public interface IRoomRepository
{
    IEnumerable<Room> GetAll();
    Room? GetById(int id);
    IEnumerable<Room> GetByBuildingCode(string buildingCode);
    IEnumerable<Room> GetFiltered(int? minCapacity, bool? hasProjector, bool? activeOnly);
    Room Add(Room room);
    Room? Update(int id, Room room);
    bool Delete(int id);
}