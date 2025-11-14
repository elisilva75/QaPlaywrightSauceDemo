using Microsoft.Playwright;

namespace QaPlaywrightSauceDemo.Pages
{
    public class InventoryPage
    {
        private readonly IPage _page;

        private ILocator PageTitle => _page.Locator(".title");
        private ILocator ShoppingCartBadge => _page.Locator(".shopping_cart_badge");
        private ILocator ShoppingCartLink => _page.Locator(".shopping_cart_link");

        public InventoryPage(IPage page)
        {
            _page = page;
        }

        public async Task<string> GetTitleAsync()
        {
            return await PageTitle.InnerTextAsync();
        }

        public async Task<bool> IsPageLoadedAsync()
        {
            try
            {
                await PageTitle.WaitForAsync(new LocatorWaitForOptions 
                { 
                    State = WaitForSelectorState.Visible,
                    Timeout = 10000
                });
                return await GetTitleAsync() == "Products";
            }
            catch
            {
                return false;
            }
        }

        public async Task AddProductToCartByNameAsync(string productName)
        {
            var productLocator = _page.Locator($".inventory_item").Filter(new LocatorFilterOptions
            {
                HasText = productName
            });
            await productLocator.Locator("button[id^='add-to-cart']").ClickAsync();
        }

        public async Task<string> GetCartItemsCountAsync()
        {
            try
            {
                if (await ShoppingCartBadge.IsVisibleAsync())
                {
                    return await ShoppingCartBadge.InnerTextAsync();
                }
                return "0";
            }
            catch
            {
                return "0";
            }
        }

        public async Task GoToCartAsync()
        {
            await ShoppingCartLink.ClickAsync();
        }
    }
}