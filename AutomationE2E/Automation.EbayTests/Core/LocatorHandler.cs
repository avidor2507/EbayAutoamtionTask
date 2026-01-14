using Automation.EbayTests.Extensions;
using Microsoft.Playwright;
using System.Threading.Tasks;

namespace Automation.EbayTests.Core
{
    public class LocatorHandler
    {
        public static LocatorHandler Instance { get; } = new LocatorHandler();
        private LocatorHandler() { }

        public async Task ClickAsync(ILocator locator, MouseButton button = MouseButton.Left, int count = 1, float duration = 0, float timeout = 0)
        {
            await locator.ClickAsync(new LocatorClickOptions()
            {
                Button = button,
                ClickCount = count,
                Delay = duration,
                Timeout = timeout,
                Force = true
            });
        }
        public async Task FillAsync(ILocator locator, string value, float timeout = 0)
        {
            await locator.FillAsync(value, new LocatorFillOptions()
            {
                Timeout = timeout,
                Force = true
            });
        }
        public async Task PressKeysAsync(ILocator locator, string key, float duration = 0, float timeout = 0)
        {
            await locator.PressAsync(key, new LocatorPressOptions()
            {
                Delay = duration,
                Timeout = timeout
            });
        }
        public async Task ScrollToViewAsync(ILocator locator, float timeout = 0)
        {
            await locator.ScrollIntoViewIfNeededAsync(new LocatorScrollIntoViewIfNeededOptions()
            {
                Timeout = timeout
            });
            await Task.Delay(1000);
        }

        public async Task AssertToBeAttachedAsync(ILocator locator, bool expected = true, float timeout = 1)
        {
            await Assertions.Expect(locator).Expect(expected).ToBeAttachedAsync(new LocatorAssertionsToBeAttachedOptions()
            {
                Timeout = timeout
            });
        }
        public async Task AssertToBeVisableAsync(ILocator locator, bool expected = true, float timeout = 1)
        {
            await Assertions.Expect(locator).Expect(expected).ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions()
            {
                Timeout = timeout
            });
        }
        public async Task AssertToBeEnabledAsync(ILocator locator, bool expected = true, float timeout = 1)
        {
            await Assertions.Expect(locator).Expect(expected).ToBeEnabledAsync(new LocatorAssertionsToBeEnabledOptions()
            {
                Timeout = timeout
            });
        }
        public async Task AssertToHaveCountAsync(ILocator locator,int count, bool expected = true, float timeout = 1)
        {
            await Assertions.Expect(locator).Expect(expected).ToHaveCountAsync(count, new LocatorAssertionsToHaveCountOptions()
            {
                Timeout = timeout
            });
        }
        public async Task AssertToHaveAttributeAsync(ILocator locator, string attribute, string value, bool expected = true, float timeout = 1)
        {
            await Assertions.Expect(locator).Expect(expected).ToHaveAttributeAsync(attribute, value, new LocatorAssertionsToHaveAttributeOptions()
            {
                Timeout = timeout
            });
        }
        public async Task AssertToHaveTextAsync(ILocator locator, string value, bool expected = true, float timeout = 1, bool ignoreCase = false, bool useInnerText = false)
        {
            await Assertions.Expect(locator).Expect(expected).ToHaveTextAsync(value, new LocatorAssertionsToHaveTextOptions()
            {
                Timeout = timeout,
                IgnoreCase = ignoreCase,
                UseInnerText = useInnerText
            });
        }

        public async Task<string> GetAttributeAsync(ILocator locator, string attributeName, float timeout = 0)
        {
            return await locator.GetAttributeAsync(attributeName, new LocatorGetAttributeOptions()
            {
                Timeout = timeout
            });
        }
        public async Task<string> GetTextAsync(ILocator locator, float timeout = 0)
        {
            return await locator.InnerTextAsync(new LocatorInnerTextOptions()
            {
                Timeout = timeout
            });
        }
    }
}
