using Automation.EbayTests.Core;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Automation.EbayTests.Elements
{
    public class SelectElement : LocatorHolder
    {
        private ILocator OpenCloseButton => Locator.Locator(".listbox-button");
        private ILocator OptionsMenu => Locator.Locator(".listbox__options");
        private ILocator ValueText => Locator.Locator(".btn__text");

        public SelectElement(ILocator locator) : base(locator)
        {
        }

        public async Task SelectRandomOptionAsync()
        {
            await LocatorHandler.AssertToBeVisableAsync(OptionsMenu, false);
            await LocatorHandler.ClickAsync(OpenCloseButton);
            await LocatorHandler.AssertToBeVisableAsync(OptionsMenu, true, 3000);

            Random random = new Random();
            IReadOnlyList<ILocator> options = await OptionsMenu.Locator(".listbox__option").AllAsync();
            int selectedIndex = random.Next(1, options.Count);
            string selectedItemText = await LocatorHandler.GetTextAsync(options[selectedIndex]);
            await LocatorHandler.ClickAsync(options[selectedIndex]);
            await LocatorHandler.AssertToBeVisableAsync(OptionsMenu, false, 3000);

            await LocatorHandler.AssertToHaveTextAsync(ValueText, selectedItemText);
        }
    }
}
