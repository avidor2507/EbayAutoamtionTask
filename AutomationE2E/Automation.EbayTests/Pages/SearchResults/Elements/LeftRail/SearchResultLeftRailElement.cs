using Automation.EbayTests.Core;
using Microsoft.Playwright;

namespace Automation.EbayTests.Pages.SearchResults.Elements.LeftRail
{
    public class SearchResultLeftRailElement : LocatorHolder
    {
        public SearchResultsLeftRailPriceSectionElement PriceSection => new SearchResultsLeftRailPriceSectionElement(GetSectionAsync(4));

        private ILocator GetSectionAsync(int index) => Locator.Locator($"#x-refine__group__{index}");

        public SearchResultLeftRailElement(ILocator locator) : base(locator)
        {
        }
    }
}
