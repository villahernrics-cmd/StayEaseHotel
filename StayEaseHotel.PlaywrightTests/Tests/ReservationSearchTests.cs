using NUnit.Framework;

namespace StayEaseHotel.PlaywrightTests.Tests;

[TestFixture]
public class ReservationSearchTests : PlaywrightSetup
{
    private async Task OpenList() { await LoginAsync(); await Page.GotoAsync($"{BaseUrl}/Reservations"); }

    [Test] public async Task TC21_ExactGuestName_ReturnsMatchingReservation()
    {
        await OpenList();
        await Page.GetByTestId("guest-search").FillAsync("Alex Santos");
        await Page.GetByTestId("search-submit").ClickAsync();
        Assert.That(await Page.GetByTestId("reservations-table").InnerTextAsync(), Does.Contain("Alex Santos"));
    }

    [Test] public async Task TC22_PartialGuestName_ReturnsMatchingReservation()
    {
        await OpenList();
        await Page.GetByTestId("guest-search").FillAsync("Alex");
        await Page.GetByTestId("search-submit").ClickAsync();
        var table = await Page.GetByTestId("reservations-table").InnerTextAsync();
        Assert.That(table, Does.Contain("Alex Santos"));
        Assert.That(table, Does.Not.Contain("Jamie Cruz"));
    }

    [Test] public async Task TC23_StatusFilter_ReturnsOnlyCheckedIn()
    {
        await OpenList();
        await Page.GetByTestId("status-search").SelectOptionAsync("Checked-In");
        await Page.GetByTestId("search-submit").ClickAsync();
        var table = await Page.GetByTestId("reservations-table").InnerTextAsync();
        Assert.That(table, Does.Contain("Jamie Cruz").And.Contain("Checked-In"));
        Assert.That(table, Does.Not.Contain("Alex Santos"));
    }

    [Test] public async Task TC24_NonexistentGuest_ShowsNoResults()
    {
        await OpenList();
        await Page.GetByTestId("guest-search").FillAsync("No Such Guest");
        await Page.GetByTestId("search-submit").ClickAsync();
        Assert.That(await Page.GetByTestId("no-results").IsVisibleAsync(), Is.True);
    }

    [Test] public async Task TC25_ClearSearch_RestoresAllReservations()
    {
        await OpenList();
        await Page.GetByTestId("guest-search").FillAsync("Alex");
        await Page.GetByTestId("search-submit").ClickAsync();
        await Page.GetByTestId("clear-search").ClickAsync();
        var table = await Page.GetByTestId("reservations-table").InnerTextAsync();
        Assert.That(table, Does.Contain("Alex Santos").And.Contain("Jamie Cruz"));
    }
}
