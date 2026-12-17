using NUnit.Framework;

namespace StayEaseHotel.PlaywrightTests.Tests;

[TestFixture]
public class ReservationTests : PlaywrightSetup
{
    private async Task OpenForm() { await LoginAsync(); await Page.GotoAsync($"{BaseUrl}/Reservations/Create"); }
    private async Task FillReservation(string guest, string room, DateTime checkIn, DateTime checkOut)
    {
        await Page.GetByTestId("guest-name").FillAsync(guest);
        await Page.GetByTestId("reservation-room").SelectOptionAsync(room);
        await Page.GetByTestId("checkin-date").FillAsync(checkIn.ToString("yyyy-MM-dd"));
        await Page.GetByTestId("checkout-date").FillAsync(checkOut.ToString("yyyy-MM-dd"));
    }

    [Test] public async Task TC11_AvailableRoom_CreatesReservation()
    {
        await OpenForm();
        await FillReservation("Taylor Green", "101", DateTime.Today.AddDays(20), DateTime.Today.AddDays(22));
        await Page.GetByTestId("save-reservation").ClickAsync();
        await Page.WaitForURLAsync("**/Reservations");
        Assert.That(await Page.GetByTestId("reservations-table").InnerTextAsync(), Does.Contain("Taylor Green"));
    }

    [Test] public async Task TC12_OverlappingReservation_IsRejected()
    {
        await OpenForm();
        await FillReservation("Overlap Guest", "101", DateTime.Today.AddDays(2), DateTime.Today.AddDays(3));
        await Page.GetByTestId("save-reservation").ClickAsync();
        Assert.That(await Page.GetByTestId("reservation-validation").InnerTextAsync(), Does.Contain("not available"));
    }

    [Test] public async Task TC13_CheckoutBeforeCheckin_IsRejected()
    {
        await OpenForm();
        await FillReservation("Date Guest", "101", DateTime.Today.AddDays(5), DateTime.Today.AddDays(4));
        await Page.GetByTestId("save-reservation").ClickAsync();
        Assert.That(await Page.GetByTestId("reservation-validation").InnerTextAsync(), Does.Contain("Check-out must be after check-in"));
    }

    [Test] public async Task TC14_OneNightStay_TotalEqualsOneRoomRate()
    {
        await OpenForm();
        await FillReservation("One Night Guest", "101", DateTime.Today.AddDays(30), DateTime.Today.AddDays(31));
        await Page.GetByTestId("save-reservation").ClickAsync();
        await Page.WaitForURLAsync("**/Reservations");
        var table = await Page.GetByTestId("reservations-table").InnerTextAsync();
        Assert.That(table, Does.Contain("One Night Guest").And.Contain("1500.00"));
    }

    [Test] public async Task TC15_ReservationDetails_AreDisplayedAccurately()
    {
        await OpenForm();
        await FillReservation("Morgan Lee", "102", DateTime.Today.AddDays(40), DateTime.Today.AddDays(42));
        await Page.GetByTestId("save-reservation").ClickAsync();
        await Page.WaitForURLAsync("**/Reservations");
        var table = await Page.GetByTestId("reservations-table").InnerTextAsync();
        Assert.That(table, Does.Contain("Morgan Lee").And.Contain("102").And.Contain("5000.00"));
    }
}
