using APBD_CW_5.Models;
using APBD_CW_5.Models.DTOs;
using APBD_CW_5.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_CW_5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController(IReservationService reservationService) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll([FromQuery] DateOnly? date, [FromQuery] ReservationStatus? status, [FromQuery] int? roomId)
    {
        if (date.HasValue || status.HasValue || roomId.HasValue)
        {
            return Ok(reservationService.GetFiltered(date, status, roomId));
        }

        return Ok(reservationService.GetAll());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById([FromRoute] int id)
    {
        return Ok(reservationService.GetById(id));
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateReservationDto reservationDto)
    {
        var reservation = reservationService.Create(reservationDto);
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update([FromRoute] int id, [FromBody] UpdateReservationDto reservationDto)
    {
        var reservation = reservationService.Update(id, reservationDto);
        return Ok(reservation);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete([FromRoute] int id)
    {
        reservationService.Delete(id);
        return NoContent();
    }
}