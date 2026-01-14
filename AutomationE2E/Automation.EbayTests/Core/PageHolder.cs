using Microsoft.Playwright;
using System;

namespace Automation.EbayTests.Core
{
    public abstract class PageHolder
    {
        protected IPage Page { get; }

        protected PageHolder(IPage page)
        {
            Page = page ?? throw new ArgumentNullException(nameof(page));
        }
    }
}
