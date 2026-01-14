using Automation.EbayTests.Helpers;
using Automation.EbayTests.Pages.Base;
using Microsoft.Playwright;
using System.Threading.Tasks;

namespace Automation.EbayTests.Pages.Cart
{
    public class CartPage : PageWithFrame
    {
        private ILocator SummeryHeader => Page.Locator(".order-summary-title");
        private ILocator TotalPrice => Page.Locator("[data-test-id='SUBTOTAL']");

        protected override ILocator PageValidatorLocator => SummeryHeader;

        public CartPage(IPage page) : base(page)
        {
        }

        public async Task<decimal> GetTotalPriceAsync()
        {
            string totalPriceText = await LocatorHandler.GetTextAsync(TotalPrice);
            return NumbersHelper.ExtractNumber(totalPriceText);
        }
    }
}
