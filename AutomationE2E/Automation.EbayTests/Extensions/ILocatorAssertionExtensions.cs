using Microsoft.Playwright;

namespace Automation.EbayTests.Extensions
{
    public static class ILocatorAssertionExtensions
    {
        public static ILocatorAssertions Expect(this ILocatorAssertions assertion, bool expect)
        {
            return expect ? assertion : assertion.Not;
        }
    }
}
