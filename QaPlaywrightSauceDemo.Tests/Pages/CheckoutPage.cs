using Microsoft.Playwright;

namespace QaPlaywrightSauceDemo.Pages
{
    public class CheckoutPage
    {
        private readonly IPage _page;

        // Locators - Step 1: Your Information
        private ILocator FirstNameInput => _page.Locator("#first-name");
        private ILocator LastNameInput => _page.Locator("#last-name");
        private ILocator PostalCodeInput => _page.Locator("#postal-code");
        private ILocator ContinueButton => _page.Locator("#continue");
        private ILocator ErrorMessage => _page.Locator("[data-test='error']");

        // Locators - Step 2: Overview
        private ILocator SummaryItems => _page.Locator(".cart_item");
        private ILocator FinishButton => _page.Locator("#finish");
        private ILocator SubtotalLabel => _page.Locator(".summary_subtotal_label");
        private ILocator TaxLabel => _page.Locator(".summary_tax_label");
        private ILocator TotalLabel => _page.Locator(".summary_total_label");

        // Locators - Step 3: Complete
        private ILocator CompleteHeader => _page.Locator(".complete-header");
        private ILocator CompleteText => _page.Locator(".complete-text");
        private ILocator BackHomeButton => _page.Locator("#back-to-products");

        public CheckoutPage(IPage page)
        {
            _page = page;
        }

        // Step 1: Your Information
        public async Task FillCustomerInfoAsync(string firstName, string lastName, string postalCode)
        {
            await FirstNameInput.FillAsync(firstName);
            await LastNameInput.FillAsync(lastName);
            await PostalCodeInput.FillAsync(postalCode);
        }

        public async Task ClickContinueAsync()
        {
            await ContinueButton.ClickAsync();
        }

        public async Task FillAndContinueAsync(string firstName, string lastName, string postalCode)
        {
            await FillCustomerInfoAsync(firstName, lastName, postalCode);
            await ClickContinueAsync();
        }

        public async Task<string> GetErrorMessageAsync()
        {
            return await ErrorMessage.InnerTextAsync();
        }

        public async Task<bool> IsErrorMessageVisibleAsync()
        {
            try
            {
                return await ErrorMessage.IsVisibleAsync();
            }
            catch
            {
                return false;
            }
        }

        // Step 2: Overview
        public async Task<int> GetSummaryItemsCountAsync()
        {
            return await SummaryItems.CountAsync();
        }

        public async Task FinishCheckoutAsync()
        {
            await FinishButton.ClickAsync();
        }

        public async Task<string> GetSubtotalAsync()
        {
            return await SubtotalLabel.InnerTextAsync();
        }

        public async Task<string> GetTaxAsync()
        {
            return await TaxLabel.InnerTextAsync();
        }

        public async Task<string> GetTotalAsync()
        {
            return await TotalLabel.InnerTextAsync();
        }

        // Step 3: Complete
        public async Task<bool> IsOrderCompleteAsync()
        {
            try
            {
                await CompleteHeader.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 10000
                });
                var headerText = await CompleteHeader.InnerTextAsync();
                return headerText.Contains("Thank you for your order", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public async Task<string> GetCompleteHeaderAsync()
        {
            return await CompleteHeader.InnerTextAsync();
        }

        public async Task<string> GetCompleteTextAsync()
        {
            return await CompleteText.InnerTextAsync();
        }

        public async Task GoBackHomeAsync()
        {
            await BackHomeButton.ClickAsync();
        }
    }
}