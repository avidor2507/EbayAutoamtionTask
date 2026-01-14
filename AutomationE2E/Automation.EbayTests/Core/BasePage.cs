using Microsoft.Playwright;
using System.Threading.Tasks;

namespace Automation.EbayTests.Core
{
    public abstract class BasePage : PageHolder
    {
        protected LocatorHandler LocatorHandler { get; }
        protected abstract ILocator PageValidatorLocator { get; }

        public BasePage(IPage page) : base(page)
        {
            LocatorHandler = LocatorHandler.Instance;
        }

        public async Task WaitForPage(float timeout = 5000, bool expected = true)
        {
            await LocatorHandler.AssertToBeVisableAsync(PageValidatorLocator, expected, timeout);
        }
    }
}
