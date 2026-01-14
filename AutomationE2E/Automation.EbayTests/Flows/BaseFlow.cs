using Automation.EbayTests.Core;
using Automation.EbayTests.Pages.Base;
using Microsoft.Playwright;

namespace Automation.EbayTests.Flows
{
    public abstract class BaseFlow : PageHolder
    {
        protected PageHeader _header;

        protected BaseFlow(IPage page, PageHeader header) : base(page)
        {
            _header = header;
        }
    }
}
