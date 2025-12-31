using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System.Threading.Tasks;
using Xunit;
using static System.Net.Mime.MediaTypeNames;

namespace PropEase.PlaywrightTests.Manage_Tests
{
    public class ProfileTests : IClassFixture<AccountPageFixture>
    {
        private readonly AccountPageFixture _accountPageFixture;
        private readonly IPage Page;

        public ProfileTests(AccountPageFixture accountPageFixture)
        {
            Page = accountPageFixture.Page;
        }

        [Fact]
        public async Task Profile_Page_Should_Display_Correct_Placeholders()
        {
            var usernameInput = Page.Locator("label[for='Username']");
            await usernameInput.WaitForAsync();

            Assert.Equal("client@gmail.com", await usernameInput.InputValueAsync());

            var phoneInput = Page.Locator("input#Input_PhoneNumber");
            await phoneInput.WaitForAsync();
            var phonePlaceholder = await phoneInput.GetAttributeAsync("placeholder");
            Assert.Equal("Enter your phone number", phonePlaceholder);
        }
        



        [Fact]
        public async Task Profile_Page_Should_Display_Correct_Labels()
        {
            //Act
            string usernameLabel = await Page.Locator("label[for='Username']").InnerTextAsync();
            string phoneNumberLabel = await Page.Locator("label[for='Input_PhoneNumber']").InnerTextAsync();

            //Assert
            Assert.Equal("Username", usernameLabel);
            Assert.Equal("Phone number", phoneNumberLabel);
        }






        [Fact]
        public async Task Profile_Page_All_Fields_Should_Be_Mandatory()
        {
            // Act
            await Page.FillAsync("input#Input_PhoneNumber", "");
            await Page.GetByRole(AriaRole.Button, new() { Name = "Save" }).ClickAsync();
            // Assert
            Assert.True(await Page.IsVisibleAsync("text=The Phone number field is required."));

        }







        [Fact]
        public async Task Profile_Page_Should_Show_Error_For_Invalid_PhoneNumber()
        {
            await Page.FillAsync("input#Input_PhoneNumber", "12345");
            await Page.GetByRole(AriaRole.Button, new() { Name = "Save" }).ClickAsync();

            Assert.True(await Page.IsVisibleAsync("text=The Phone Number is invalid."));
        }
        //}





        [Fact]
        public async Task Profile_Page_Should_Save_Details_Successfully()
        {
            //Arrange
            await Page.FillAsync("input#Input_PhoneNumber", "+919313239491");
            //Act
            await Page.GetByRole(AriaRole.Button, new() { Name = "Save" }).ClickAsync();
            Assert.True(await Page.IsVisibleAsync("text=Your profile has been updated"));
        }

    }
}




