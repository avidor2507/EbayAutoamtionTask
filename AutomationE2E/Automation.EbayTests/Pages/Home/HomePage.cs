using Automation.EbayTests.Pages.Base;
using Microsoft.Playwright;

namespace Automation.EbayTests.Pages.Home
{
    public class HomePage : PageWithFrame
    {
        private ILocator Banner => Page.Locator(".vl-banner-full-bleed__container");
        protected override ILocator PageValidatorLocator => Banner;

        public HomePage(IPage page) : base(page) { }
    }
}
