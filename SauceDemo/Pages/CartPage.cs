using Microsoft.Playwright;

namespace SauceDemo.Tests.Pages;

public class CartPage
{
    private readonly IPage _page;

    public CartPage(IPage page)
    {
        _page = page;
    }

    public ILocator ItemWithPrice(string price) => _page.GetByText(price, new() { Exact = true });

    public async Task RemoveItemByPriceAsync(string price)
    {
        await _page.GetByText(price, new() { Exact = true })
            .First
            .Locator("..")
            .GetByRole(AriaRole.Button, new() { Name = "Remove" })
            .ClickAsync();
    }

    public async Task ContinueShoppingAsync()
    {
        await _page.GetByRole(AriaRole.Button, new() { Name = "Continue Shopping" }).ClickAsync();
    }

    public async Task CheckoutAsync()
    {
        await _page.GetByRole(AriaRole.Button, new() { Name = "Checkout" }).ClickAsync();
    }
}