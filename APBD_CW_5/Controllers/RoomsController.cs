using APBD_CW_5.Models.DTOs;
using APBD_CW_5.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_CW_5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController(IRoomService roomService) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery] bool? activeOnly)
    {
        if (minCapacity.HasValue || hasProjector.HasValue || activeOnly.HasValue)
        {
            return Ok(roomService.GetFiltered(minCapacity, hasProjector, activeOnly));
        }

        return Ok(roomService.GetAll());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById([FromRoute] int id)
    {
        return Ok(roomService.GetById(id));
    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult GetByBuildingCode([FromRoute] string buildingCode)
    {
        return Ok(roomService.GetByBuildingCode(buildingCode));
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateRoomDto roomDto)
    {
        var room = roomService.Create(roomDto);
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update([FromRoute] int id, [FromBody] UpdateRoomDto roomDto)
    {
        var room = roomService.Update(id, roomDto);
        return Ok(room);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete([FromRoute] int id)
    {
        roomService.Delete(id);
        return NoContent();
    }
}