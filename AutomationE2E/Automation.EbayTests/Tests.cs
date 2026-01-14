using Automation.EbayTests.Flows;
using Automation.EbayTests.Models;
using Automation.EbayTests.Pages.Home;
using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;

namespace Automation.EbayTests
{
    [TestClass]
    public class Tests : PageTest
    {
        //TODO: move to json file
        string baseUrl = "https://www.ebay.com/";
        string username = ""; 
        string password = "";
        string query = "shoes";
        int topK = 5;
        SearchItemPriceOptions priceOptions = new SearchItemPriceOptions() { MaxPrice = 220 };

        [TestMethod]
        public async Task Test()
        {
            HomePage homePage = new HomePage(Page);
            LoginFlows loginFlows = new LoginFlows(Page, homePage.PageHeader);
            ItemListFlows itemListFlows = new ItemListFlows(Page, homePage.PageHeader);
            CartFlows cartFlows = new CartFlows(Page, homePage.PageHeader);

            await Page.GotoAsync(baseUrl, new PageGotoOptions() { WaitUntil = WaitUntilState.DOMContentLoaded });
            await homePage.WaitForPage();

            await loginFlows.SucessToLoginAsync(username, password);
            string[] itemUrls = await itemListFlows.SearchItemsByNameUnderPriceAsync(query, priceOptions, topK);
            await itemListFlows.AddItemsToCartAsync(itemUrls);
            await cartFlows.AssertCartTotalNotExceedsAsync(priceOptions.MaxPrice.Value, topK);
        }
    }
}
