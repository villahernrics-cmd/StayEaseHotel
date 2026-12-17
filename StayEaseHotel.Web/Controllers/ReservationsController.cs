using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StayEaseHotel.Web.Data;
using StayEaseHotel.Web.Models;

namespace StayEaseHotel.Web.Controllers;

[Authorize]
public class ReservationsController(HotelStore store) : Controller
{
    public IActionResult Index(string? guestName, string? status)
    {
        var results = store.Reservations.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(guestName))
            results = results.Where(r => r.GuestName.Contains(guestName, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(status))
            results = results.Where(r => r.Status == status);
        ViewBag.GuestName = guestName;
        ViewBag.Status = status;
        return View(results.OrderByDescending(r => r.Id).ToList());
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Rooms = store.Rooms;
        return View(new Reservation());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(Reservation reservation)
    {
        ViewBag.Rooms = store.Rooms;
        if (!ModelState.IsValid) return View(reservation);
        if (store.AddReservation(reservation, out var error))
        {
            TempData["Success"] = "Reservation created successfully.";
            return RedirectToAction(nameof(Index));
        }
        ModelState.AddModelError("", error);
        return View(reservation);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult CheckIn(int id)
    {
        if (!store.CheckIn(id)) TempData["Error"] = "Only confirmed reservations can be checked in.";
        else TempData["Success"] = "Guest checked in successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult CheckOut(int id)
    {
        if (!store.CheckOut(id)) TempData["Error"] = "Only checked-in reservations can be checked out.";
        else TempData["Success"] = "Guest checked out successfully.";
        return RedirectToAction(nameof(Index));
    }
}
