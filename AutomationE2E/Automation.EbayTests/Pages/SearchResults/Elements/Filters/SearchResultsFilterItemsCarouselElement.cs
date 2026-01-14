using Automation.EbayTests.Core;
using Microsoft.Playwright;
using System.Threading.Tasks;

namespace Automation.EbayTests.Pages.SearchResults.Elements.Filters
{
    public class SearchResultsFilterItemsCarouselElement : LocatorHolder
    {
        private ILocator ItemLocator => Locator.Locator("li");

        public SearchResultsFilterItemsCarouselElement(ILocator locator) : base(locator)
        {
        }

        public async Task<bool> HasAnyFilterAsync()
        {
            return await ItemLocator.CountAsync() > 0;
        }
        public async Task AssertToHaveAnyFilterAsync(bool expected = true, float timeout = 1)
        {
            await LocatorHandler.AssertToHaveCountAsync(ItemLocator, 0, !expected, timeout);
        }

        public async Task<bool> HasFilterItemAsync(string item)
        {
            return await ItemLocator.Filter(new LocatorFilterOptions() { HasText = item }).CountAsync() > 0;
        }
        public async Task AssertToHaveFilterAsync(string item, bool expected = true, float timeout = 1)
        {
            await LocatorHandler.AssertToHaveCountAsync(ItemLocator.Filter(new LocatorFilterOptions() { HasText = item }), 0, !expected, timeout);
        }
    }
}
