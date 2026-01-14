using Automation.EbayTests.Models;
using Automation.EbayTests.Pages.Base;
using Automation.EbayTests.Pages.Item;
using Automation.EbayTests.Pages.SearchResults;
using Microsoft.Playwright;
using System.Threading.Tasks;

namespace Automation.EbayTests.Flows
{
    public class ItemListFlows : BaseFlow
    {
        public ItemListFlows(IPage page, PageHeader header) : base(page, header) { }

        public async Task<string[]> SearchItemsByNameUnderPriceAsync(string query, SearchItemPriceOptions options = null, int topK = 1)
        {
            await _header.AssertExist();
            await _header.SearchAsync(query);
            SearchReultsPage searchReultsPage = new SearchReultsPage(Page);
            await searchReultsPage.WaitForPage();
            await searchReultsPage.FilterItemsAsync(options);
            return await searchReultsPage.GetItems(topK);
        }
        public async Task AddItemsToCartAsync(string[] urls)
        {
            ItemPage itemPage = new ItemPage(Page);
            foreach (string url in urls)
            {
                await Page.GotoAsync(url);
                await itemPage.WaitForPage();

                await itemPage.FillRandomConditionIfNeededAsync();
                await itemPage.AddToCartAsync();
                //TODO: add screenshot for item page after added
            }
        }
    }
}
