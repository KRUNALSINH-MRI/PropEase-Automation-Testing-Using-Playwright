using Microsoft.Playwright;
using System.Threading.Tasks;
using Xunit;

namespace PropEase.PlaywrightTests.Fixtures
{
    public class OwnerDashboardFixture : IAsyncLifetime
    {
        public IPlaywright Playwright { get; private set; }
        public IBrowser Browser { get; private set; }
        public IPage Page { get; private set; }

        public async Task InitializeAsync()
        {
            Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
            Browser = await Playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions()
            {
                Headless = false
            });

            var Context = await Browser.NewContextAsync();
            Page = await Context.NewPageAsync();

            await Page.GotoAsync("https://localhost:7298");
            await Page.ClickAsync("text=Login");
            await Page.FillAsync("input#Input_Email", "krunal@gmail.com");
            await Page.FillAsync("input#Input_Password", "Krunal@12");
            await Page.ClickAsync("button#login-submit");
            await Page.WaitForURLAsync("https://localhost:7298/Properties");
            await Page.GetByRole(AriaRole.Link, new() { Name = "My Dashboard" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Owner/Dashboard");
        }

        public async Task DisposeAsync()
        {
            await Browser.CloseAsync();
            Playwright.Dispose();
        }
    }

}



