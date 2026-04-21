using ConsoleApp1.Models;

namespace ConsoleApp1.Data;

public static class SharedData
{
    public static List<Room> Rooms = new List<Room> 
    { 
        new Room { Id = 1, Name = "Room 101", BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = true, IsActive = true }, 
        new Room { Id = 2, Name = "Room 102", BuildingCode = "A", Floor = 1, Capacity = 15, HasProjector = false, IsActive = true }, 
        new Room { Id = 3, Name = "Room 201", BuildingCode = "B", Floor = 2, Capacity = 50, HasProjector = true, IsActive = true }, 
        new Room { Id = 4, Name = "Room 202", BuildingCode = "B", Floor = 2, Capacity = 20, HasProjector = true, IsActive = true },
        new Room { Id = 5, Name = "Room 301", BuildingCode = "C", Floor = 3, Capacity = 10, HasProjector = false, IsActive = false } 
    }; 

    public static List<Reservation> Reservations = new List<Reservation> 
    { 
        new Reservation { 
            Id = 1, 
            RoomId = 1, 
            OrganizerName = "Organizer 1", 
            Topic = "Introduction to .NET", 
            Date = new DateTime(2026, 05, 10), 
            StartTime = new TimeSpan(09, 0, 0), 
            EndTime = new TimeSpan(11, 0, 0), 
            Status = Status.COMFIRMED
        },
        new Reservation { 
            Id = 2, 
            RoomId = 2, 
            OrganizerName = "Organizer 2", 
            Topic = "Project Planning", 
            Date = new DateTime(2026, 05, 11), 
            StartTime = new TimeSpan(14, 0, 0), 
            EndTime = new TimeSpan(16, 0, 0), 
            Status = Status.PLANNED 
        }
    };
        
}