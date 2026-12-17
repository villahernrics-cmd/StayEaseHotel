using NUnit.Framework;

namespace StayEaseHotel.PlaywrightTests.Tests;

[TestFixture]
public class LoginTests : PlaywrightSetup
{
    [Test] public async Task TC01_ValidCredentials_OpenDashboard()
    {
        await LoginAsync();
        Assert.That(await Page.GetByRole(Microsoft.Playwright.AriaRole.Heading, new() { Name = "Hotel Dashboard" }).IsVisibleAsync(), Is.True);
    }

    [Test] public async Task TC02_InvalidPassword_IsRejected()
    {
        await Page.GetByTestId("username").FillAsync("admin");
        await Page.GetByTestId("password").FillAsync("wrong");
        await Page.GetByTestId("login-submit").ClickAsync();
        Assert.That(await Page.GetByTestId("login-error").InnerTextAsync(), Does.Contain("Invalid username or password"));
    }

    [Test] public async Task TC03_UnknownUser_IsRejected()
    {
        await Page.GetByTestId("username").FillAsync("unknown");
        await Page.GetByTestId("password").FillAsync("anything");
        await Page.GetByTestId("login-submit").ClickAsync();
        Assert.That(await Page.GetByTestId("login-error").InnerTextAsync(), Does.Contain("Invalid username or password"));
    }

    [Test] public async Task TC04_EmptyPassword_IsBlockedByRequiredField()
    {
        await Page.GetByTestId("username").FillAsync("admin");
        await Page.GetByTestId("login-submit").ClickAsync();
        Assert.That(await Page.GetByTestId("password").EvaluateAsync<bool>("e => !e.checkValidity()"), Is.True);
    }

    [Test] public async Task TC05_Logout_ProtectedPageRedirectsToLogin()
    {
        await LoginAsync();
        await Page.GetByTestId("logout").ClickAsync();
        await Page.WaitForURLAsync("**/Account/Login");
        await Page.GotoAsync($"{BaseUrl}/Dashboard");
        await Page.WaitForURLAsync("**/Account/Login**");
        Assert.That(Page.Url, Does.Contain("/Account/Login"));
    }
}
