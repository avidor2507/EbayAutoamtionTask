using Automation.EbayTests.Core;
using Automation.EbayTests.Models;
using Microsoft.Playwright;
using System.Threading.Tasks;

namespace Automation.EbayTests.Pages.SearchResults.Elements.LeftRail
{
    public class SearchResultsLeftRailPriceSectionElement : LocatorHolder
    {
        private ILocator PriceRange => Locator.Locator(".price-range");
        private ILocator MinPriceInput => PriceRange.Nth(0).Locator("input");
        private ILocator MaxPriceInput => PriceRange.Nth(1).Locator("input");
        private ILocator SubmitPriceRangeButton => Locator.GetByTitle("Submit price range");

        public SearchResultsLeftRailPriceSectionElement(ILocator locator) : base(locator)
        {
        }

        public async Task FilterPriceAsync(SearchItemPriceOptions options)
        {
            if (options == null)
                return;

            if (options.MinPrice.HasValue || options.MaxPrice.HasValue)
            {
                if (options.MinPrice.HasValue)
                {
                    await LocatorHandler.AssertToBeVisableAsync(MinPriceInput);
                    await LocatorHandler.ScrollToViewAsync(MinPriceInput);
                    await LocatorHandler.ClickAsync(MinPriceInput);
                    await Task.Delay(1000);
                    await LocatorHandler.FillAsync(MinPriceInput, options.MinPrice.Value.ToString());
                    await LocatorHandler.PressKeysAsync(MinPriceInput, "Tab");
                    await Task.Delay(1000);
                }
                if (options.MaxPrice.HasValue)
                {
                    await LocatorHandler.AssertToBeVisableAsync(MaxPriceInput);
                    await LocatorHandler.ScrollToViewAsync(MaxPriceInput);
                    await LocatorHandler.ClickAsync(MaxPriceInput);
                    await Task.Delay(1000);
                    await LocatorHandler.FillAsync(MaxPriceInput, options.MaxPrice.Value.ToString());
                    await LocatorHandler.PressKeysAsync(MinPriceInput, "Tab");
                    await Task.Delay(1000);
                }
                await LocatorHandler.AssertToBeVisableAsync(SubmitPriceRangeButton);
                await LocatorHandler.ScrollToViewAsync(SubmitPriceRangeButton);
                await LocatorHandler.ClickAsync(SubmitPriceRangeButton);
                await Task.Delay(1000);
            }
        }
    }
}
