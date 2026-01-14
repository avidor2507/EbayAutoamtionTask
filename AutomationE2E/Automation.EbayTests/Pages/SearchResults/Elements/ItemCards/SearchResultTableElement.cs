using Microsoft.Playwright;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using Automation.EbayTests.Core;

namespace Automation.EbayTests.Pages.SearchResults.Elements.ItemCards
{
    public class SearchResultTableElement : LocatorHolder
    {
        private ILocator Items => Locator.Locator("li");
        private ILocator NextPageButton => Locator.Locator(".pagination__next");

        public SearchResultTableElement(ILocator locator) : base(locator) { }

        public async Task<string[]> GetItemUrlsAsync(int topK = 1, int maxPageToScan = 50)
        {
            if (topK < 0)
                throw new ArgumentOutOfRangeException("top k can't be negativ.", nameof(topK));

            if (topK == 0)
                return Array.Empty<string>();

            List<string> results = new List<string>();
            int pagesScanned = 0;

            while (results.Count < topK && pagesScanned < maxPageToScan)
            {
                pagesScanned++;

                //assert first item in page is exist
                await LocatorHandler.AssertToBeVisableAsync(Items.First);

                int itemCount = await Items.CountAsync() - 1;
                int remaining = topK - results.Count;
                int take = Math.Min(remaining, itemCount);

                for (int i = 0; i < take; i++)
                {
                    SearchResultItemElement item = new SearchResultItemElement(Items.Nth(i));
                    string url = await item.GetUrlAsync();
                    results.Add(url);
                }

                if (results.Count >= topK)
                    break;

                if (!await HasNextPageAsync())
                    break;

                await GoToNextPageAsync();
            }

            return results.ToArray();
        }

        public async Task<bool> HasNextPageAsync()
        {
            string disabled = await LocatorHandler.GetAttributeAsync(NextPageButton,"aria-disabled");
            return disabled == "true";
        }
        public async Task GoToNextPageAsync()
        {
            await LocatorHandler.ClickAsync(NextPageButton);
        }
    }
}
