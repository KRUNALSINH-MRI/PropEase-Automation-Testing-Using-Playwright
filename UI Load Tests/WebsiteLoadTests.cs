using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System.Threading.Tasks;
using Xunit;

namespace PropEase.PlaywrightTests.UI_Load_Tests
{
    public class WebsiteLoadTests : IClassFixture<PlaywrightFixture>
    {
        private readonly PlaywrightFixture _fixture;

        public WebsiteLoadTests(PlaywrightFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task Website_Should_Load()
        {
            //Arrange
            var Context = await _fixture.Browser.NewContextAsync();
            var Page = await Context.NewPageAsync();

            //Act
            var response = await Page.GotoAsync("https://localhost:7298");

            //Assert
            Assert.NotNull(response);
            Assert.True(response.Ok, "Website did not load successfully");

            Assert.Contains("PropEase", await Page.TitleAsync());
        }
    }

}



