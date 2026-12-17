using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace StayEaseHotel.Web.Controllers;

public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
    {
        if (username == "admin" && password == "StayEase@123")
        {
            var claims = new[] {
                new Claim(ClaimTypes.Name, "admin"),
                new Claim("FullName", "StayEase Administrator")
            };
            var identity = new ClaimsIdentity(claims, "StayEaseCookie");
            await HttpContext.SignInAsync("StayEaseCookie", new ClaimsPrincipal(identity));
            return LocalRedirect(string.IsNullOrWhiteSpace(returnUrl) ? "/Dashboard" : returnUrl);
        }
        ModelState.AddModelError("", "Invalid username or password.");
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("StayEaseCookie");
        return RedirectToAction(nameof(Login));
    }
}
