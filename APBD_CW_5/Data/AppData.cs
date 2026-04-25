using APBD_CW_5.Models;

namespace APBD_CW_5.Data;

public class AppData
{
    public static List<Room> Rooms { get; } =
    [
        new Room
        {
            Id = 1, Name = "Sala A1", BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = true, IsActive = true,
        },
        new Room
        {
            Id = 2, Name = "Sala A2", BuildingCode = "A", Floor = 1, Capacity = 20, HasProjector = false, IsActive = true
        },
        new Room
        {
            Id = 3, Name = "Lab B1", BuildingCode = "B", Floor = 2, Capacity = 15, HasProjector = true, IsActive = true
        },
        new Room
        {
            Id = 4, Name = "Aula C1", BuildingCode = "C", Floor = 0, Capacity = 50, HasProjector = true, IsActive = false
        },
        new Room
        {
            Id = 5, Name = "Lab B2", BuildingCode = "B", Floor = 3, Capacity = 25, HasProjector = true, IsActive = true
        },
    ];

    public static List<Reservation> Reservations { get; } =
    [
        new Reservation
        {
            Id = 1, RoomId = 1, OrganizerName = "Jan Nowak",
            Topic = "Wprowadzenie do REST API",
            Date = new DateOnly(2026, 5, 10),
            StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(11, 0, 0),
            Status = ReservationStatus.Confirmed
        },
        new Reservation
        {
            Id = 2, RoomId = 1, OrganizerName = "Maria Kowalska",
            Topic = "ASP.NET Core Basics",
            Date = new DateOnly(2026, 5, 10),
            StartTime = new TimeSpan(12, 0, 0), EndTime = new TimeSpan(14, 0, 0),
            Status = ReservationStatus.Planned
        },
        new Reservation
        {
            Id = 3, RoomId = 2, OrganizerName = "Piotr Wiśniewski",
            Topic = "C# LINQ Workshop",
            Date = new DateOnly(2026, 5, 11),
            StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(12, 30, 0),
            Status = ReservationStatus.Confirmed
        },
        new Reservation
        {
            Id = 4, RoomId = 3, OrganizerName = "Anna Lewandowska",
            Topic = "Docker i Kubernetes",
            Date = new DateOnly(2026, 5, 12),
            StartTime = new TimeSpan(13, 0, 0), EndTime = new TimeSpan(15, 0, 0),
            Status = ReservationStatus.Planned
        },
        new Reservation
        {
            Id = 5, RoomId = 5, OrganizerName = "Tomasz Zając",
            Topic = "Entity Framework Core",
            Date = new DateOnly(2026, 5, 13),
            StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(11, 30, 0),
            Status = ReservationStatus.Confirmed
        },
        new Reservation
        {
            Id = 6, RoomId = 2, OrganizerName = "Katarzyna Dąbrowska",
            Topic = "Git i GitHub Flow",
            Date = new DateOnly(2026, 5, 13),
            StartTime = new TimeSpan(14, 0, 0), EndTime = new TimeSpan(16, 0, 0),
            Status = ReservationStatus.Cancelled
        },
    ];

    private static int _nextRoomId = 6;
    private static int _nextReservationId = 7;

    public static int NextRoomId() => _nextRoomId++;
    public static int NextReservationId() => _nextReservationId++;
}