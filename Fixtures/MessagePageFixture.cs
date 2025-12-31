using Microsoft.Playwright;
using System.Threading.Tasks;
using Xunit;

namespace PropEase.PlaywrightTests.Fixtures
{
    public class MessagePageFixture : IAsyncLifetime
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

            // Navigate to the login page
            await Page.GotoAsync("https://localhost:7298");
            await Page.ClickAsync("text=Login");
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Login");
            await Page.FillAsync("input#Input_Email", "client@gmail.com");
            await Page.FillAsync("input#Input_Password", "Client@123");
            await Page.ClickAsync("button#login-submit");
            await Page.WaitForURLAsync("https://localhost:7298/Home/Index");
            await Page.ClickAsync("text=Properties");
            await Page.WaitForURLAsync("**/Properties");
            await Page.GetByRole(AriaRole.Link, new() { Name = "📩 Contact" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Messages/ContactOwner/**");
            await Page.Locator("textarea[name='Message']").WaitForAsync();


        }

        public async Task DisposeAsync()
        {
            await Browser.CloseAsync();
            Playwright.Dispose();
        }
    }

}



