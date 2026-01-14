using Automation.EbayTests.Core;
using Microsoft.Playwright;
using System;
using System.Threading.Tasks;

namespace Automation.EbayTests.Pages.Base
{
    public class PageHeader
    {
        private ILocator SearchInput => Page.Locator("#gh-ac");
        private ILocator SearchButton => Page.Locator("#gh-search-btn");
        private ILocator SignInLink => Page.Locator(".gh-identity-signed-out-unrecognized").GetByText("Sign in");
        private ILocator CartIcon => Page.Locator(".gh-cart");

        private LocatorHandler LocatorHandler { get; }
        private IPage Page { get; }

        public PageHeader(IPage page)
        {
            Page = page ?? throw new ArgumentNullException(nameof(page));
            LocatorHandler = LocatorHandler.Instance;
        }

        public async Task SearchAsync(string query)
        {
            if (query == null)
                throw new ArgumentNullException("Query cannot be null.", nameof(query));

            await LocatorHandler.FillAsync(SearchInput, query);
            await LocatorHandler.ClickAsync(SearchButton);
        }
        public async Task ClickSignInAsync()
        {
            await LocatorHandler.ClickAsync(SignInLink);
        }
        public async Task AssertLogedIn(bool expected = true)
        {
            await LocatorHandler.AssertToBeAttachedAsync(SignInLink, !expected);
        }
        public async Task GoToCartAsync()
        {
            await LocatorHandler.ClickAsync(CartIcon);
        }

        public async Task AssertExist(bool expected = true)
        {
            await LocatorHandler.AssertToBeAttachedAsync(SearchInput, expected);
        }
    }
}
