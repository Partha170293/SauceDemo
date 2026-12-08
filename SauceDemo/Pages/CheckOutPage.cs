using Microsoft.Playwright;

namespace SauceDemo.Tests.Pages;

public class CheckoutPage
{
    private readonly IPage _page;

    public CheckoutPage(IPage page)
    {
        _page = page;
    }

    public ILocator ConfirmationHeader => _page.GetByRole(AriaRole.Heading, new() { Name = "Thank you for your order!" });
    public ILocator CartBadge(string count) => _page.GetByText(count, new() { Exact = true });

    public async Task CompleteOrderAsync(string firstName, string lastName, string postalCode)
    {
        await _page.GetByPlaceholder("First Name").FillAsync(firstName);
        await _page.GetByPlaceholder("Last Name").FillAsync(lastName);
        await _page.GetByPlaceholder("Zip/Postal Code").FillAsync(postalCode);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Continue" }).ClickAsync();
        await _page.GetByRole(AriaRole.Button, new() { Name = "Finish" }).ClickAsync();
    }

    public async Task LogoutAsync()
    {
        await _page.GetByRole(AriaRole.Button, new() { Name = "Open Menu" }).ClickAsync();
        await _page.GetByText("Logout", new() { Exact = true }).ClickAsync();
    }
}