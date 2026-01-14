using Automation.EbayTests.Core;
using Microsoft.Playwright;
using System.Threading.Tasks;

namespace Automation.EbayTests.Pages.SignIn
{
    public class SignInPage : BasePage
    {
        private ILocator GreatingText => Page.Locator("#greeting-msg");
        private ILocator UserNameInput => Page.Locator("#userid");
        private ILocator PasswordInput => Page.Locator("#pass");
        private ILocator ContinueButton => Page.Locator("#signin-continue-btn");
        private ILocator SignInButton => Page.Locator("#sgnBt");
        protected override ILocator PageValidatorLocator => GreatingText;

        public SignInPage(IPage page) : base(page) { }

        public async Task SignIn(string username, string password)
        {
            await LocatorHandler.AssertToBeAttachedAsync(PasswordInput, false);
            await LocatorHandler.AssertToBeAttachedAsync(SignInButton, false);
            await LocatorHandler.AssertToBeAttachedAsync(ContinueButton, true);
            await LocatorHandler.AssertToBeAttachedAsync(UserNameInput, true);

            await LocatorHandler.FillAsync(UserNameInput, username);
            await LocatorHandler.ClickAsync(ContinueButton);

            await LocatorHandler.AssertToBeAttachedAsync(PasswordInput, true);
            await LocatorHandler.AssertToBeAttachedAsync(SignInButton, true);
            await LocatorHandler.AssertToBeAttachedAsync(ContinueButton, false);
            await LocatorHandler.AssertToBeAttachedAsync(UserNameInput, false);

            await LocatorHandler.FillAsync(PasswordInput, password);
            await LocatorHandler.AssertToBeEnabledAsync(SignInButton);
            await LocatorHandler.ClickAsync(SignInButton);
        }
    }
}
