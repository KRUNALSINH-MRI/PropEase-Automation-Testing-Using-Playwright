using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System.Threading.Tasks;
using Xunit;
using static System.Net.Mime.MediaTypeNames;

namespace PropEase.PlaywrightTests.Manage_Tests
{
    public class AccountLinkTests : IClassFixture<AccountPageFixture>
    {
        private readonly AccountPageFixture _accountPageFixture;
        private readonly IPage Page;

        public AccountLinkTests(AccountPageFixture accountPageFixture)
        {
            Page = accountPageFixture.Page;
        }

        [Fact]
        public async Task Profile_Link_Should_Redirect_To_Correct_Page()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Profile" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage");
            Assert.Equal("https://localhost:7298/Identity/Account/Manage", Page.Url);
        }




        [Fact]
        public async Task Email_Link_Should_Redirect_To_Correct_Page()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Email" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/Email");
            Assert.Equal("https://localhost:7298/Identity/Account/Manage/Email", Page.Url);
        }





        [Fact]
        public async Task Password_Link_Should_Redirect_To_Correct_Page()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Password" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/ChangePassword");
            Assert.Equal("https://localhost:7298/Identity/Account/Manage/ChangePassword", Page.Url);
        }




        [Fact]
        public async Task TwoFactorAuthentication_Link_Should_Redirect_To_Correct_Page()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Two-Factor Auth" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/TwoFactorAuthentication");
            Assert.Equal("https://localhost:7298/Identity/Account/Manage/TwoFactorAuthentication", Page.Url);
        }




        [Fact]
        public async Task Personal_Data_Link_Should_Redirect_To_Correct_Page()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Personal Data" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/PersonalData");
            Assert.Equal("https://localhost:7298/Identity/Account/Manage/PersonalData", Page.Url);
        }
    }
}




