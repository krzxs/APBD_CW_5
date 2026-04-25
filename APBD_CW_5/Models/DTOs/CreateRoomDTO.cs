using System.ComponentModel.DataAnnotations;

namespace APBD_CW_5.Models.DTOs;

public class CreateRoomDto
{
    [Required] public required string Name { get; set; }

    [Required] public required string BuildingCode { get; set; }

    public int Floor { get; set; }

    [Range(1, int.MaxValue)] public int Capacity { get; set; }

    public bool HasProjector { get; set; }

    public bool IsActive { get; set; }
}