using NUnit.Framework;
using Microsoft.Playwright;

namespace StayEaseHotel.PlaywrightTests.Tests;

[TestFixture]
public class RoomTests : PlaywrightSetup
{
    private async Task OpenCreate() { await LoginAsync(); await Page.GotoAsync($"{BaseUrl}/Rooms/Create"); }

    [Test] public async Task TC06_ValidRoom_IsRegistered()
    {
        await OpenCreate();
        await Page.GetByTestId("room-number").FillAsync("201");
        await Page.GetByTestId("room-type").SelectOptionAsync("Suite");
        await Page.GetByTestId("room-rate").FillAsync("3500");
        await Page.GetByTestId("save-room").ClickAsync();
        await Page.WaitForURLAsync("**/Rooms");
        Assert.That(await Page.GetByTestId("rooms-table").InnerTextAsync(), Does.Contain("201"));
    }

    [Test] public async Task TC07_MissingRoomNumber_IsRejected()
    {
        await OpenCreate();
        await Page.GetByTestId("room-type").SelectOptionAsync("Single");
        await Page.GetByTestId("room-rate").FillAsync("1200");
        await Page.GetByTestId("save-room").ClickAsync();
        Assert.That(Page.Url, Does.Contain("/Rooms/Create"));
        Assert.That(await Page.GetByTestId("validation").InnerTextAsync(), Does.Contain("Room number"));
    }

    [Test] public async Task TC08_DuplicateRoomNumber_IsRejected()
    {
        await OpenCreate();
        await Page.GetByTestId("room-number").FillAsync("101");
        await Page.GetByTestId("room-type").SelectOptionAsync("Single");
        await Page.GetByTestId("room-rate").FillAsync("1500");
        await Page.GetByTestId("save-room").ClickAsync();
        Assert.That(await Page.GetByTestId("validation").InnerTextAsync(), Does.Contain("already exists"));
    }

    [Test] public async Task TC09_ZeroRate_IsRejected()
    {
        await OpenCreate();
        await Page.GetByTestId("room-number").FillAsync("202");
        await Page.GetByTestId("room-type").SelectOptionAsync("Single");
        await Page.GetByTestId("room-rate").FillAsync("0");
        await Page.GetByTestId("save-room").ClickAsync();
        Assert.That(Page.Url, Does.Contain("/Rooms/Create"));
        Assert.That(await Page.GetByTestId("validation").InnerTextAsync(), Does.Contain("Rate"));
    }

    [Test] public async Task TC10_RoomList_DisplaysSeededRoomDetails()
    {
        await LoginAsync();
        await Page.GotoAsync($"{BaseUrl}/Rooms");
        var table = await Page.GetByTestId("rooms-table").InnerTextAsync();
        Assert.That(table, Does.Contain("101").And.Contain("Single").And.Contain("1500"));
    }
}
