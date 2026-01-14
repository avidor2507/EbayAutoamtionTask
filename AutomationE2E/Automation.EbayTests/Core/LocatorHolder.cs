using Microsoft.Playwright;

namespace Automation.EbayTests.Core
{
    public abstract class LocatorHolder
    {
        public ILocator Locator { get; }
        protected LocatorHandler LocatorHandler { get; }

        protected LocatorHolder(ILocator locator)
        {
            Locator = locator;
            LocatorHandler = LocatorHandler.Instance;
        }
    }
}
