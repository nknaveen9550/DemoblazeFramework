using Reqnroll;
using AutomationFramework.Utilities;

namespace AutomationFramework;

[Binding]
public class Hooks
{
    [BeforeScenario]
    public async Task BeforeScenario()
    {
        await DriverFactory.InitBrowser();
    }

    [AfterScenario]
    public async Task AfterScenario()
    {
        await Task.Delay(10000);
        await DriverFactory.CloseBrowser();
    }
}