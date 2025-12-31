using Microsoft.Playwright;
using System.Threading.Tasks;
using Xunit;
using PropEase.PlaywrightTests.Fixtures;

namespace PropEase.PlaywrightTests.UI_Load_Tests
{
    public class RegisterLoadTests : IClassFixture<PlaywrightFixture>
    {
        private readonly PlaywrightFixture _fixture;

        public RegisterLoadTests(PlaywrightFixture fixture) { 
            _fixture = fixture;
        }

        [Fact]
        public async Task RegisterPage_Should_Load()
        {
            //Arrange
            var Context = await _fixture.Browser.NewContextAsync();
            var Page = await Context.NewPageAsync();

            //Act
            var response = await Page.GotoAsync("https://localhost:7298/Identity/Account/Register");

            //Assert
            Assert.NotNull(response);
            Assert.True(response.Ok, "Register Page did not load successfully");

        }
    }

}



