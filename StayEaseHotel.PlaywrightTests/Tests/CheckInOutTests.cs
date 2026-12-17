using NUnit.Framework;
using Microsoft.Playwright;

namespace StayEaseHotel.PlaywrightTests.Tests;

[TestFixture]
public class CheckInOutTests : PlaywrightSetup
{
    private async Task OpenList() { await LoginAsync(); await Page.GotoAsync($"{BaseUrl}/Reservations"); }

    private async Task<ILocator> CreateReservation(string guest)
    {
        await Page.GotoAsync($"{BaseUrl}/Reservations/Create");
        var testNumber = int.Parse(new string(guest.Where(char.IsDigit).ToArray()));
        var start = DateTime.Today.AddDays(50 + testNumber);
        await Page.GetByTestId("guest-name").FillAsync(guest);
        await Page.GetByTestId("reservation-room").SelectOptionAsync("101");
        await Page.GetByTestId("checkin-date").FillAsync(start.ToString("yyyy-MM-dd"));
        await Page.GetByTestId("checkout-date").FillAsync(start.AddDays(1).ToString("yyyy-MM-dd"));
        await Page.GetByTestId("save-reservation").ClickAsync();
        await Page.WaitForURLAsync("**/Reservations");
        return Page.Locator("tr").Filter(new() { HasText = guest });
    }

    [Test] public async Task TC16_ConfirmedReservation_CanCheckIn()
    {
        await OpenList();
        var row = await CreateReservation("TC16 Guest");
        await row.GetByRole(AriaRole.Button, new() { Name = "Check In" }).ClickAsync();
        await Page.WaitForLoadStateAsync();
        Assert.That(await row.InnerTextAsync(), Does.Contain("Checked-In"));
    }

    [Test] public async Task TC17_AlreadyCheckedInReservation_HasNoCheckInAction()
    {
        await OpenList();
        var row = Page.Locator("tr[data-reservation-id='2']");
        Assert.That(await row.GetByRole(AriaRole.Button, new() { Name = "Check In" }).CountAsync(), Is.EqualTo(0));
    }

    [Test] public async Task TC18_ConfirmedReservation_CannotCheckOutDirectly()
    {
        await OpenList();
        var row = await CreateReservation("TC18 Guest");
        Assert.That(await row.GetByRole(AriaRole.Button, new() { Name = "Check Out" }).CountAsync(), Is.EqualTo(0));
    }

    [Test] public async Task TC19_CheckedInReservation_CanCheckOut()
    {
        await OpenList();
        var row = await CreateReservation("TC19 Guest");
        await row.GetByRole(AriaRole.Button, new() { Name = "Check In" }).ClickAsync();
        await Page.WaitForLoadStateAsync();
        row = Page.Locator("tr").Filter(new() { HasText = "TC19 Guest" });
        await row.GetByRole(AriaRole.Button, new() { Name = "Check Out" }).ClickAsync();
        await Page.WaitForLoadStateAsync();
        Assert.That(await row.InnerTextAsync(), Does.Contain("Checked-Out"));
    }

    [Test] public async Task TC20_CompletedReservation_RemainsInReservationHistory()
    {
        await OpenList();
        var row = await CreateReservation("TC20 Guest");
        await row.GetByRole(AriaRole.Button, new() { Name = "Check In" }).ClickAsync();
        await Page.WaitForLoadStateAsync();
        row = Page.Locator("tr").Filter(new() { HasText = "TC20 Guest" });
        await row.GetByRole(AriaRole.Button, new() { Name = "Check Out" }).ClickAsync();
        await Page.WaitForLoadStateAsync();
        Assert.That(await row.IsVisibleAsync(), Is.True);
        Assert.That(await row.InnerTextAsync(), Does.Contain("Checked-Out"));
    }
}
