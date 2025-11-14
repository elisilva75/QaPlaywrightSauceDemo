using Microsoft.Playwright;

namespace QaPlaywrightSauceDemo.Pages
{
    public class CartPage
    {
        private readonly IPage _page;

        private ILocator CartItems => _page.Locator(".cart_item");
        private ILocator CartItemNames => _page.Locator(".inventory_item_name");
        private ILocator CheckoutButton => _page.Locator("#checkout");
        private ILocator ContinueShoppingButton => _page.Locator("#continue-shopping");
        private ILocator RemoveButtons => _page.Locator("button[id^='remove']");
        private ILocator CartBadge => _page.Locator(".shopping_cart_badge");

        public CartPage(IPage page)
        {
            _page = page;
        }

        public async Task<int> GetItemsCountAsync()
        {
            return await CartItems.CountAsync();
        }

        public async Task<string> GetItemNameByIndexAsync(int index)
        {
            return await CartItemNames.Nth(index).InnerTextAsync();
        }

        public async Task<List<string>> GetAllItemNamesAsync()
        {
            var count = await CartItemNames.CountAsync();
            var names = new List<string>();

            for (int i = 0; i < count; i++)
            {
                names.Add(await CartItemNames.Nth(i).InnerTextAsync());
            }

            return names;
        }

        public async Task GoToCheckoutAsync()
        {
            await CheckoutButton.ClickAsync();
        }

        public async Task ContinueShoppingAsync()
        {
            await ContinueShoppingButton.ClickAsync();
        }

        public async Task RemoveItemByIndexAsync(int index)
        {
            await RemoveButtons.Nth(index).ClickAsync();
        }

        public async Task<bool> IsCheckoutButtonVisibleAsync()
        {
            return await CheckoutButton.IsVisibleAsync();
        }

        public async Task<bool> IsCartEmptyAsync()
        {
            try
            {
                return !await CartBadge.IsVisibleAsync();
            }
            catch
            {
                return true;
            }
        }
    }
}