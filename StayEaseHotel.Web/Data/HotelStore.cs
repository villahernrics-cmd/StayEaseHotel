using StayEaseHotel.Web.Models;

namespace StayEaseHotel.Web.Data;

public class HotelStore
{
    private readonly object _lock = new();
    private int _nextRoomId = 3;
    private int _nextReservationId = 3;

    public List<Room> Rooms { get; } =
    [
        new Room { Id = 1, RoomNumber = "101", RoomType = "Single", Rate = 1500, Status = "Available" },
        new Room { Id = 2, RoomNumber = "102", RoomType = "Deluxe", Rate = 2500, Status = "Available" }
    ];

    public List<Reservation> Reservations { get; } =
    [
        new Reservation { Id = 1, GuestName = "Alex Santos", RoomNumber = "101",
            CheckIn = DateTime.Today.AddDays(2), CheckOut = DateTime.Today.AddDays(4),
            Total = 3000, Status = "Confirmed" },
        new Reservation { Id = 2, GuestName = "Jamie Cruz", RoomNumber = "102",
            CheckIn = DateTime.Today.AddDays(-1), CheckOut = DateTime.Today.AddDays(1),
            Total = 5000, Status = "Checked-In" }
    ];

    public bool AddRoom(Room room)
    {
        lock (_lock)
        {
            if (Rooms.Any(r => r.RoomNumber.Equals(room.RoomNumber, StringComparison.OrdinalIgnoreCase)))
                return false;
            room.Id = _nextRoomId++;
            room.Status = "Available";
            Rooms.Add(room);
            return true;
        }
    }

    public bool RoomAvailable(string roomNumber, DateTime from, DateTime to)
    {
        return !Reservations.Any(r => r.RoomNumber == roomNumber &&
            r.Status != "Checked-Out" && r.Status != "Cancelled" &&
            from < r.CheckOut && to > r.CheckIn);
    }

    public bool AddReservation(Reservation reservation, out string error)
    {
        lock (_lock)
        {
            var room = Rooms.FirstOrDefault(r => r.RoomNumber == reservation.RoomNumber);
            if (room is null) { error = "Select a valid room."; return false; }
            if (reservation.CheckOut.Date <= reservation.CheckIn.Date)
            { error = "Check-out must be after check-in."; return false; }
            if (!RoomAvailable(reservation.RoomNumber, reservation.CheckIn, reservation.CheckOut))
            { error = "Room is not available for the selected dates."; return false; }
            var nights = (reservation.CheckOut.Date - reservation.CheckIn.Date).Days;
            reservation.Total = room.Rate * nights;
            reservation.Id = _nextReservationId++;
            reservation.Status = "Confirmed";
            Reservations.Add(reservation);
            error = "";
            return true;
        }
    }

    public bool CheckIn(int id)
    {
        var item = Reservations.FirstOrDefault(r => r.Id == id);
        if (item is null || item.Status != "Confirmed") return false;
        item.Status = "Checked-In";
        var room = Rooms.FirstOrDefault(r => r.RoomNumber == item.RoomNumber);
        if (room is not null) room.Status = "Occupied";
        return true;
    }

    public bool CheckOut(int id)
    {
        var item = Reservations.FirstOrDefault(r => r.Id == id);
        if (item is null || item.Status != "Checked-In") return false;
        item.Status = "Checked-Out";
        var room = Rooms.FirstOrDefault(r => r.RoomNumber == item.RoomNumber);
        if (room is not null) room.Status = "Available";
        return true;
    }
}
