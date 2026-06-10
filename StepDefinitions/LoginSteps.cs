using NUnit.Framework;
using AutomationFramework.Pages;
using AutomationFramework.Utilities;
using Reqnroll;

namespace AutomationFramework.StepDefinitions
{
    [Binding]
    public class LoginSteps
    {
        private LoginPage loginPage;

        [Given(@"User launches Demoblaze application")]
        public async Task GivenUserLaunchesApplication()
        {
            await DriverFactory.InitBrowser();
            loginPage = new LoginPage(DriverFactory.Page);
        }

        [When(@"User clicks Login menu")]
        public async Task WhenUserClicksLoginMenu()
        {
            await loginPage.ClickLoginMenu();
        }

        [When(@"User enters username ""(.*)""")]
        public async Task WhenUserEntersUsername(string username)
        {
            await loginPage.EnterUsername(username);
        }

        [When(@"User enters password ""(.*)""")]
        public async Task WhenUserEntersPassword(string password)
        {
            await loginPage.EnterPassword(password);
        }

        [When(@"User clicks Login button")]
        public async Task WhenUserClicksLoginButton()
        {
            await loginPage.ClickLoginButton();
        }

        [Then(@"User should be logged in successfully")]
        public async Task ThenUserShouldBeLoggedInSuccessfully()
        {
            string actualUser = await loginPage.GetLoggedInUser();

            Assert.That(actualUser.Contains("Welcome"),
                "Login Failed");

            await DriverFactory.CloseBrowser();
        }
    }
}