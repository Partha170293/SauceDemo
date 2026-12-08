using Microsoft.Playwright;

namespace SauceDemo.Tests.Pages;

public class LoginPage
{
    private readonly IPage _page;

    public LoginPage(IPage page)
    {
        _page = page;
    }

    public ILocator LoginButton => _page.GetByRole(AriaRole.Button, new() { Name = "Login" });

    public async Task GotoAsync()
    {
        await _page.GotoAsync("https://www.saucedemo.com/");
    }

    public async Task<string> GetStandardUsernameAsync()
    {
        string text = await _page.GetByText("Accepted usernames are:").Locator("..").InnerTextAsync();
        string[] lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        return lines[1].Trim();
    }

    public async Task<string> GetPasswordAsync()
    {
        string text = await _page.GetByText("Password for all users:").Locator("..").InnerTextAsync();
        string[] lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        return lines[1].Trim();
    }

    public async Task LoginAsync(string username, string password)
    {
        await _page.GetByPlaceholder("Username").FillAsync(username);
        await _page.GetByPlaceholder("Password").FillAsync(password);
        await LoginButton.ClickAsync();
    }
}