using System.ComponentModel.DataAnnotations;
using APBD_CW_5.Validations;

namespace APBD_CW_5.Models.DTOs;

public class CreateReservationDto
{
    public int RoomId { get; set; }

    [Required] public required string OrganizerName { get; set; }

    [Required] public required string Topic { get; set; }

    public DateOnly Date { get; set; }

    public TimeSpan StartTime { get; set; }

    [EndAfterStart(nameof(StartTime))] public TimeSpan EndTime { get; set; }

    [EnumDataType(typeof(ReservationStatus), ErrorMessage = "Unknown reservation status")]
    public ReservationStatus Status { get; set; }
}