using APBD_CW_5.Models;
using APBD_CW_5.Models.DTOs;

namespace APBD_CW_5.Services;

public interface IRoomService
{
    IEnumerable<Room> GetAll();
    Room GetById(int id);
    IEnumerable<Room> GetByBuildingCode(string buildingCode);
    IEnumerable<Room> GetFiltered(int? minCapacity, bool? hasProjector, bool? activeOnly);
    Room Create(CreateRoomDto dto);
    Room Update(int id, UpdateRoomDto dto);
    void Delete(int id);
}