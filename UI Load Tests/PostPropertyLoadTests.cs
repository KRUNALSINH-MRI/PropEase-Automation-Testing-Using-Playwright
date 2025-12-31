using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System.Threading.Tasks;
using Xunit;

namespace PropEase.PlaywrightTests.UI_Load_Tests
{
    public class PostPropertyLoadTests : IClassFixture<PlaywrightFixture>
    {
        private readonly PlaywrightFixture _fixture;

        public PostPropertyLoadTests(PlaywrightFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task Create_Page_Should_Load()
        {
            //Arrange
            var Context = await _fixture.Browser.NewContextAsync();
            var Page = await Context.NewPageAsync();

            await Page.GotoAsync("https://localhost:7298");
            await Page.ClickAsync("text=Login");
            await Page.FillAsync("input#Input_Email", "owner@gmail.com");
            await Page.FillAsync("input#Input_Password", "Owner@123");
            await Page.ClickAsync("button#login-submit");
            await Page.WaitForURLAsync("https://localhost:7298/Properties");
            await Page.GotoAsync("https://localhost:7298");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Post Your Property" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Properties/Create");
            Assert.Equal("https://localhost:7298/Properties/Create", Page.Url);

        }


        [Fact]
        public async Task Create_Page_Should_Not_Load_Without_LoggedIn()
        {
            //Arrange
            var Context = await _fixture.Browser.NewContextAsync();
            var Page = await Context.NewPageAsync();

            await Page.GotoAsync("https://localhost:7298");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Post Your Property" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Login");
            Assert.Equal("https://localhost:7298/Identity/Account/Login", Page.Url);

        }




        [Fact]
        public async Task Create_Page_Should_Load_Succesfully()
        {
            //Arrange
            var Context = await _fixture.Browser.NewContextAsync();
            var Page = await Context.NewPageAsync();

            await Page.GotoAsync("https://localhost:7298");
            await Page.ClickAsync("text=Login");
            await Page.FillAsync("input#Input_Email", "owner@gmail.com");
            await Page.FillAsync("input#Input_Password", "Owner@123");
            await Page.ClickAsync("button#login-submit");
            await Page.WaitForURLAsync("https://localhost:7298/Properties");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Add New Property" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Properties/Create");
            Assert.Equal("https://localhost:7298/Properties/Create", Page.Url);

        }
    }

}



