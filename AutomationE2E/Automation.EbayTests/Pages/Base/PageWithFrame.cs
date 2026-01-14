using Automation.EbayTests.Core;
using Microsoft.Playwright;

namespace Automation.EbayTests.Pages.Base
{
    public abstract class PageWithFrame : BasePage
    {
        public PageHeader PageHeader { get; }

        protected PageWithFrame(IPage page) : base(page)
        {
            PageHeader = new PageHeader(page);
        }
    }
}
