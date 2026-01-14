using Automation.EbayTests.Core;
using Microsoft.Playwright;
using System.Threading.Tasks;

namespace Automation.EbayTests.Pages.SearchResults.Elements.ItemCards
{
    public class SearchResultItemElement : LocatorHolder
    {
        private ILocator Link => Locator.Locator(".s-card__link").First;

        public SearchResultItemElement(ILocator locator) : base(locator) { }

        public async Task<string> GetUrlAsync()
        {
            return await Link.GetAttributeAsync("href");
        }
    }
}
