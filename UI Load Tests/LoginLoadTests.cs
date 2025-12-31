using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System.Threading.Tasks;
using Xunit;

namespace PropEase.PlaywrightTests.UI_Load_Tests
{
    public class LoginLoadTests : IClassFixture<PlaywrightFixture>
    {
        private readonly PlaywrightFixture _fixture;

        public LoginLoadTests(PlaywrightFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task LoginPage_Should_Load()
        {
            var Context = await _fixture.Browser.NewContextAsync();
            var Page = await Context.NewPageAsync();

            //Act
            var response = await Page.GotoAsync("https://localhost:7298/Identity/Account/Login");

            //Assert
            Assert.NotNull(response);
            Assert.True(response.Ok, "Login Page did not load successfully");

        }
    }

}



