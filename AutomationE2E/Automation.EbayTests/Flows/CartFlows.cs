using Automation.EbayTests.Pages.Base;
using Automation.EbayTests.Pages.Cart;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;

namespace Automation.EbayTests.Flows
{
    public class CartFlows : BaseFlow
    {
        public CartFlows(IPage page, PageHeader header) : base(page, header) { }

        public async Task AssertCartTotalNotExceedsAsync(decimal maxItemPrice, int itemCount)
        {
            await _header.GoToCartAsync();
            CartPage cartPage = new CartPage(Page);
            await cartPage.WaitForPage();
            decimal currentTotalPrice = await cartPage.GetTotalPriceAsync();
            decimal budget = maxItemPrice * itemCount;
            bool lowerThen = currentTotalPrice <= budget;
            Assert.IsTrue(lowerThen, $"Cart total {currentTotalPrice} is greater than {budget} budget");
            //TODO: screenshot cart page
        }
    }
}
