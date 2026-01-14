using Automation.EbayTests.Elements;
using Automation.EbayTests.Pages.Base;
using Microsoft.Playwright;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Automation.EbayTests.Pages.Item
{
    public class ItemPage : PageWithFrame
    {
        private ILocator Title => Page.Locator(".x-item-title__mainTitle");
        private ILocator ConditionSection => Page.Locator("[data-testid='x-msku-evo']");
        private ILocator ActionButtonList => Page.Locator("[data-testid='x-buybox-cta']");
        private ILocator DialogWindow => Page.Locator(".keyboard-trap--active");
        protected override ILocator PageValidatorLocator => Title;


        public ItemPage(IPage page) : base(page) { }

        public async Task FillRandomConditionIfNeededAsync()
        {
            IReadOnlyList<ILocator> options = await ConditionSection.Locator(".x-sku").AllAsync();

            foreach (ILocator option in options)
            {
                await LocatorHandler.ScrollToViewAsync(option);
                SelectElement selectElement = new SelectElement(option);
                await selectElement.SelectRandomOptionAsync();
            }
        }
        public async Task AddToCartAsync()
        {
            await LocatorHandler.AssertToBeVisableAsync(DialogWindow, false);
            await LocatorHandler.ClickAsync(GetActionButtonByIndex(1));
            await LocatorHandler.AssertToBeVisableAsync(DialogWindow, timeout: 3000);
            await LocatorHandler.ClickAsync(DialogWindow.Locator("[aria-label='Close dialog']"));
            await LocatorHandler.AssertToBeVisableAsync(DialogWindow, false, 3000);
        }

        private ILocator GetActionButtonByIndex(int index) => ActionButtonList.Locator("li").Nth(index);
    }
}
