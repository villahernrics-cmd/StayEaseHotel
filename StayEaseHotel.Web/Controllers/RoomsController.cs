using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StayEaseHotel.Web.Data;
using StayEaseHotel.Web.Models;

namespace StayEaseHotel.Web.Controllers;

[Authorize]
public class RoomsController(HotelStore store) : Controller
{
    public IActionResult Index() => View(store.Rooms.OrderBy(r => r.RoomNumber).ToList());

    [HttpGet]
    public IActionResult Create() => View(new Room());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(Room room)
    {
        if (store.Rooms.Any(r => r.RoomNumber.Equals(room.RoomNumber, StringComparison.OrdinalIgnoreCase)))
            ModelState.AddModelError(nameof(room.RoomNumber), "Room number already exists.");
        if (!ModelState.IsValid) return View(room);
        store.AddRoom(room);
        TempData["Success"] = "Room registered successfully.";
        return RedirectToAction(nameof(Index));
    }
}
