using Microsoft.Playwright;
using NUnit.Framework;

namespace StayEaseHotel.PlaywrightTests;

public class PlaywrightSetup
{
    protected IPlaywright Playwright = null!;
    protected IBrowser Browser = null!;
    protected IBrowserContext Context = null!;
    protected IPage Page = null!;
    protected const string BaseUrl = "https://localhost:49842";

    [SetUp]
    public async Task SetUp()
    {
        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        Browser = await Playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false,
            SlowMo = 500
        });
        Context = await Browser.NewContextAsync(new BrowserNewContextOptions
        {
            IgnoreHTTPSErrors = true
        });
        Page = await Context.NewPageAsync();
        await Page.GotoAsync($"{BaseUrl}/Account/Login");
    }

    protected async Task LoginAsync()
    {
        await Page.GetByTestId("username").FillAsync("admin");
        await Page.GetByTestId("password").FillAsync("StayEase@123");
        await Page.GetByTestId("login-submit").ClickAsync();
        await Page.WaitForURLAsync("**/Dashboard");
    }

    [TearDown]
    public async Task TearDown()
    {
        if (Browser is not null) await Browser.CloseAsync();
        Playwright?.Dispose();
    }
}
