using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StayEaseHotel.Web.Data;

namespace StayEaseHotel.Web.Controllers;

[Authorize]
public class DashboardController(HotelStore store) : Controller
{
    public IActionResult Index()
    {
        ViewBag.RoomCount = store.Rooms.Count;
        ViewBag.AvailableCount = store.Rooms.Count(r => r.Status == "Available");
        ViewBag.ReservationCount = store.Reservations.Count;
        ViewBag.OccupiedCount = store.Rooms.Count(r => r.Status == "Occupied");
        return View();
    }
}
