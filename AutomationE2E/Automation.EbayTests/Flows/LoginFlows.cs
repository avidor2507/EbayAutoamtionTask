using Automation.EbayTests.Pages.Base;
using Automation.EbayTests.Pages.SignIn;
using Microsoft.Playwright;
using System.Threading.Tasks;

namespace Automation.EbayTests.Flows
{
    public class LoginFlows : BaseFlow
    {
        public LoginFlows(IPage page, PageHeader header) : base(page, header) { }

        public async Task SucessToLoginAsync(string username, string password)
        {
            await _header.AssertLogedIn(false);
            await _header.ClickSignInAsync();
            SignInPage signInPage = new SignInPage(Page);
            await signInPage.WaitForPage();
            await signInPage.SignIn(username, password);
            await signInPage.WaitForPage(expected: false);
            await _header.AssertLogedIn();
        }
    }
}
