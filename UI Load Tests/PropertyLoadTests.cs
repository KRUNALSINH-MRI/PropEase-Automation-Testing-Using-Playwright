using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System.Threading.Tasks;
using Xunit;

namespace PropEase.PlaywrightTests.UI_Load_Tests
{
    public class PropertyLoadTests : IClassFixture<PlaywrightFixture>
    {
        private readonly PlaywrightFixture _fixture;

        public PropertyLoadTests(PlaywrightFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task PropertiesPage_Should_Load()
        {
            //Arrange
            var Context = await _fixture.Browser.NewContextAsync();
            var Page = await Context.NewPageAsync();

            //Act
            var response = await Page.GotoAsync("https://localhost:7298/Properties");

            //Assert
            Assert.NotNull(response);
            Assert.True(response.Ok, "Properties did not load successfully");

        }
    }

}



