using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System;
using System.Buffers.Text;
using System.Security.Principal;
using System.Threading.Tasks;
using Xunit;

namespace PropEase.PlaywrightTests.UI_Load_Tests
{
    public class NavbarLinkTests : IClassFixture<PlaywrightFixture>
    {
        private readonly PlaywrightFixture _fixture;

        public NavbarLinkTests(PlaywrightFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task PropEase_Logo_Should_Load_The_Landing_Page_When_Clicked ()
        {
            var Context = await _fixture.Browser.NewContextAsync();
            var Page = await Context.NewPageAsync();
            string BaseURL = "https://localhost:7298";
            string HomeURl = $"{BaseURL}/";

            string[] PagesToTests =
            {
                $"{BaseURL}",
                $"{BaseURL}/Contact",
                $"{BaseURL}/Properties",
                $"{BaseURL}/Home/Privacy"

            };
            foreach (var PageURL in PagesToTests)
            {
                await Page.GotoAsync(PageURL);
                await Page.ClickAsync("text=PropEase");
                await Page.WaitForURLAsync(HomeURl);
                string CurrentURL = Page.Url;
                Assert.Equal(HomeURl, CurrentURL);
            }

        }




        [Fact]
        public async Task Properties_Link_Should_Display_List_When_Clicked()
        {
            var Context = await _fixture.Browser.NewContextAsync();
            var Page = await Context.NewPageAsync();
            string BaseURL = "https://localhost:7298";
            string PropertiesURl = $"{BaseURL}/Properties";

            string[] PagesToTests =
            {
                $"{BaseURL}",
                $"{BaseURL}/Contact",
                $"{BaseURL}/Properties",
                $"{BaseURL}/Home/Privacy"

            };
            foreach (var PageURL in PagesToTests)
            {
                await Page.GotoAsync(PageURL);
                await Page.ClickAsync("text=Properties");
                await Page.WaitForURLAsync(PropertiesURl);
                string CurrentURL = Page.Url;
                Assert.Equal(PropertiesURl, CurrentURL);
            }

        }




        [Fact]
        public async Task Contact_Link_Should_Display_Form_When_Clicked()
        {
            var Context = await _fixture.Browser.NewContextAsync();
            var Page = await Context.NewPageAsync();
            string BaseURL = "https://localhost:7298";
            string ContactURl = $"{BaseURL}/Contact";

            string[] PagesToTests =
            {
                $"{BaseURL}",
                $"{BaseURL}/Contact",
                $"{BaseURL}/Properties",
                $"{BaseURL}/Home/Privacy"

            };
            foreach (var PageURL in PagesToTests)
            {
                await Page.GotoAsync(PageURL);
                await Page.ClickAsync("text=Contact");
                await Page.WaitForURLAsync(ContactURl);
                string CurrentURL = Page.Url;
                Assert.Equal(ContactURl, CurrentURL);
            }

        }




        [Fact]
        public async Task PostProperties_Link_Should_Display_List_When_Clicked()
        {
            var Context = await _fixture.Browser.NewContextAsync();
            var Page = await Context.NewPageAsync();
            string BaseURL = "https://localhost:7298";
            string PostPropertiesURl = $"{BaseURL}/Identity/Account/Login";

            string[] PagesToTests =
            {
                $"{BaseURL}",
                $"{BaseURL}/Contact",
                $"{BaseURL}/Properties",
                $"{BaseURL}/Home/Privacy"

            };
            foreach (var PageURL in PagesToTests)
            {
                await Page.GotoAsync(PageURL);
                await Page.ClickAsync("text=Post Property");
                await Page.WaitForURLAsync(PostPropertiesURl);
                string CurrentURL = Page.Url;
                Assert.Equal(PostPropertiesURl, CurrentURL);
            }

        }




        [Fact]
        public async Task Register_Link_Should_Display_RegisterPage_When_Clicked()
        {
            var Context = await _fixture.Browser.NewContextAsync();
            var Page = await Context.NewPageAsync();
            string BaseURL = "https://localhost:7298";
            string RegisterURl = $"{BaseURL}/Identity/Account/Register";

            string[] PagesToTests =
            {
                $"{BaseURL}",
                $"{BaseURL}/Contact",
                $"{BaseURL}/Properties",
                $"{BaseURL}/Home/Privacy"

            };
            foreach (var PageURL in PagesToTests)
            {
                await Page.GotoAsync(PageURL);
                await Page.ClickAsync("text=Register");
                await Page.WaitForURLAsync(RegisterURl);
                string CurrentURL = Page.Url;
                Assert.Equal(RegisterURl, CurrentURL);
            }

        }




        [Fact]
        public async Task Login_Link_Should_Display_LoginPage_When_Clicked()
        {
            var Context = await _fixture.Browser.NewContextAsync();
            var Page = await Context.NewPageAsync();
            string BaseURL = "https://localhost:7298";
            string LoginURl = $"{BaseURL}/Identity/Account/Login";

            string[] PagesToTests =
            {
                $"{BaseURL}",
                $"{BaseURL}/Contact",
                $"{BaseURL}/Properties",
                $"{BaseURL}/Home/Privacy"

            };
            foreach (var PageURL in PagesToTests)
            {
                await Page.GotoAsync(PageURL);
                await Page.ClickAsync("text=Login");
                await Page.WaitForURLAsync(LoginURl);
                string CurrentURL = Page.Url;
                Assert.Equal(LoginURl, CurrentURL);
            }

        }




        [Fact]
        public async Task Post_Your_Property_Button_Should_Display_LoginPage_When_Clicked()
        {
            var Context = await _fixture.Browser.NewContextAsync();
            var Page = await Context.NewPageAsync();
            await Page.GotoAsync("https://localhost:7298");
            await Page.ClickAsync("text=Post Your Property");
            string LoginURl = $"https://localhost:7298/Identity/Account/Login";
            await Page.WaitForURLAsync(LoginURl);
            string CurrentURL = Page.Url;
            Assert.Equal(LoginURl, CurrentURL);

        }




        [Fact]
        public async Task Privacy_Policy_Link_Should_Display_PrivacyPage_When_Clicked()
        {
            var Context = await _fixture.Browser.NewContextAsync();
            var Page = await Context.NewPageAsync();
            await Page.GotoAsync("https://localhost:7298");
            await Page.ClickAsync("text=Privacy Policy");
            string PrivacyURl = $"https://localhost:7298/Home/Privacy";
            await Page.WaitForURLAsync(PrivacyURl);
            string CurrentURL = Page.Url;
            Assert.Equal(PrivacyURl, CurrentURL);

        }

    }
}

