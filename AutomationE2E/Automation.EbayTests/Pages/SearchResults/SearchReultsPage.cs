using Automation.EbayTests.Models;
using Automation.EbayTests.Pages.Base;
using Automation.EbayTests.Pages.SearchResults.Elements.Filters;
using Automation.EbayTests.Pages.SearchResults.Elements.ItemCards;
using Automation.EbayTests.Pages.SearchResults.Elements.LeftRail;
using Microsoft.Playwright;
using System.Threading.Tasks;

namespace Automation.EbayTests.Pages.SearchResults
{
    public class SearchReultsPage : PageWithFrame
    {
        private SearchResultLeftRailElement LeftRail => new SearchResultLeftRailElement(Page.Locator(".srp-rail__left").First);
        private SearchResultTableElement ItemTable => new SearchResultTableElement(Page.Locator(".srp-results"));
        private SearchResultsFilterItemsCarouselElement FilterItemsCarousel => new SearchResultsFilterItemsCarouselElement(Page.Locator("[aria-label='Filters']").Locator(".carousel__list"));
        protected override ILocator PageValidatorLocator => LeftRail.Locator;

        public SearchReultsPage(IPage page) : base(page) { }

        public async Task FilterItemsAsync(SearchItemPriceOptions options)
        {
            await LeftRail.PriceSection.FilterPriceAsync(options);
            await FilterItemsCarousel.AssertToHaveAnyFilterAsync(timeout: 5000);
        }
        public async Task<string[]> GetItems(int topK = 1)
        {
            return await ItemTable.GetItemUrlsAsync(topK);
        }
    }
}
