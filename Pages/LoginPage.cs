using Microsoft.Playwright;

namespace AutomationFramework.Pages
{
    public class LoginPage
    {
        private readonly IPage page;

        public LoginPage(IPage page)
        {
            this.page = page;
        }

        public async Task ClickLoginMenu()
        {
            await page.Locator("#login2").ClickAsync();
        }

        public async Task EnterUsername(string username)
        {
            await page.Locator("#loginusername").FillAsync(username);
        }

        public async Task EnterPassword(string password)
        {
            await page.Locator("#loginpassword").FillAsync(password);
        }

        public async Task ClickLoginButton()
        {
            await page.Locator("button[onclick='logIn()']").ClickAsync();
        }

        public async Task<string> GetLoggedInUser()
        {
            await page.WaitForTimeoutAsync(3000);
            return await page.Locator("#nameofuser").TextContentAsync();
        }
    }
}