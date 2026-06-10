using Microsoft.Playwright;

namespace AutomationFramework.Utilities
{
    public class DriverFactory
    {
        public static IPage Page;
        private static IBrowser browser;
        private static IPlaywright playwright;

        public static async Task InitBrowser()
        {
            playwright = await Playwright.CreateAsync();

            browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

            var context = await browser.NewContextAsync();

            Page = await context.NewPageAsync();

            await Page.GotoAsync(ConfigReader.BaseUrl);
        }

        public static async Task CloseBrowser()
        {
            await browser.CloseAsync();
        }
    }
}