namespace ASP_Training.Models;

public static class AppData
{
    public static List<Room> Rooms { get; } = new()
    {
        
        new Room
        {
            Id = 1, Name = "Room 1", BuildingCode = "B", Capacity = 80, Floor = 1, HasProjector = true, IsActive = true
        },

    };

    public static List<Reservation> Reservations { get; } = new()
    {

        new Reservation{Id = 1, EndTIme = new TimeOnly(9,0), StartTime = new TimeOnly(7,1),
            Status = "confirmed", Date = new DateOnly(2026, 07, 15), OrganizerName = "Andrew", RoomId = 14, Topic = "Podstawy Rest API"}


    };


}