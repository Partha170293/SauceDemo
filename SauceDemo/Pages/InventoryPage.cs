using System.Globalization;
using Microsoft.Playwright;

namespace SauceDemo.Tests.Pages;

public class InventoryPage
{
    private readonly IPage _page;

    public InventoryPage(IPage page)
    {
        _page = page;
    }

    public async Task<string> GetHighestPriceAsync()
    {
        var prices = await _page.GetByText("$").AllInnerTextsAsync();
        return prices.MaxBy(p => decimal.Parse(p.Replace("$", ""), CultureInfo.InvariantCulture))!;
    }

    public async Task<string> GetLowestPriceAsync()
    {
        var prices = await _page.GetByText("$").AllInnerTextsAsync();
        return prices.MinBy(p => decimal.Parse(p.Replace("$", ""), CultureInfo.InvariantCulture))!;
    }

    public async Task AddToCartByPriceAsync(string price)
    {
        await _page.GetByText(price, new() { Exact = true })
            .First
            .Locator("..")
            .GetByRole(AriaRole.Button, new() { Name = "Add to cart" })
            .ClickAsync();
    }

    public async Task SortByNameAtoZAsync()
    {
        await _page.GetByRole(AriaRole.Combobox).SelectOptionAsync("Name (A to Z)");
    }

    public async Task AddLastProductToCartAsync()
    {
        await _page.GetByRole(AriaRole.Button, new() { Name = "Add to cart" }).Last.ClickAsync();
    }

    public async Task GoToCartAsync(string expectedCount)
    {
        await _page.GetByText(expectedCount, new() { Exact = true }).ClickAsync();
    }
}