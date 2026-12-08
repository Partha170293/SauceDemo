using Microsoft.Playwright.NUnit;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests.Tests;

[TestFixture]
public class PurchaseFlowTests : PageTest
{
    [Test]
    public async Task CompletePurchaseFlow_ShouldSucceed()
    {
        var loginPage = new LoginPage(Page);
        var inventoryPage = new InventoryPage(Page);
        var cartPage = new CartPage(Page);
        var checkoutPage = new CheckoutPage(Page);

        // 1 & 2. Get standard credentials dynamically and log in
        await loginPage.GotoAsync();
        string username = await loginPage.GetStandardUsernameAsync();
        string password = await loginPage.GetPasswordAsync();
        await loginPage.LoginAsync(username, password);

        // 3. Add highest and lowest priced products
        string highestPrice = await inventoryPage.GetHighestPriceAsync();
        string lowestPrice = await inventoryPage.GetLowestPriceAsync();

        await inventoryPage.AddToCartByPriceAsync(highestPrice);
        await inventoryPage.AddToCartByPriceAsync(lowestPrice);

        // 4. Remove highest priced item and verify cart content
        await inventoryPage.GoToCartAsync("2");
        await cartPage.RemoveItemByPriceAsync(highestPrice);

        await Expect(cartPage.ItemWithPrice(highestPrice)).Not.ToBeVisibleAsync();
        await Expect(cartPage.ItemWithPrice(lowestPrice)).ToBeVisibleAsync();

        // 5. Sort by Name (A to Z) and add the last product
        await cartPage.ContinueShoppingAsync();
        await inventoryPage.SortByNameAtoZAsync();
        await inventoryPage.AddLastProductToCartAsync();

        // 6 & 7. Go to checkout and finish the order
        await inventoryPage.GoToCartAsync("2");
        await cartPage.CheckoutAsync();
        await checkoutPage.CompleteOrderAsync("Parthasarathy", "Saravanan", "600099");

        // 8 & 9. Verify order is placed and cart is empty
        await Expect(checkoutPage.ConfirmationHeader).ToBeVisibleAsync();
        await Expect(checkoutPage.CartBadge("2")).Not.ToBeVisibleAsync();

        // 10. Log out
        await checkoutPage.LogoutAsync();
        await Expect(loginPage.LoginButton).ToBeVisibleAsync();
    }
}