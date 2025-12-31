using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System.Threading.Tasks;
using Xunit;
using static System.Net.Mime.MediaTypeNames;

namespace PropEase.PlaywrightTests.Manage_Tests
{
    public class EmailTests : IClassFixture<AccountPageFixture>
    {
        private readonly AccountPageFixture _accountPageFixture;
        private readonly IPage Page;

        public EmailTests(AccountPageFixture accountPageFixture)
        {
            Page = accountPageFixture.Page;
        }

        [Fact]
        public async Task Email_Page_Should_Display_Correct_Placeholders()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Email" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/Email");
            var usernameInput = Page.Locator("label[for='Email']");
            await usernameInput.WaitForAsync();

            Assert.Equal("client@gmail.com", await usernameInput.InputValueAsync());

            var newEmailInput = Page.Locator("input#Input_NewEmail");
            await newEmailInput.WaitForAsync();
            var newEmailPlaceholder = await newEmailInput.GetAttributeAsync("placeholder");
            Assert.Equal("Enter new email address", newEmailPlaceholder);
        }




        [Fact]
        public async Task Email_Page_Should_Display_Correct_Labels()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Email" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/Email");
            //Act
            string emailLabel = await Page.Locator("label[for='Email']").InnerTextAsync();
            string newEmailLabel = await Page.Locator("label[for='Input_NewEmail']").InnerTextAsync();

            //Assert
            Assert.Equal("Email", emailLabel);
            Assert.Equal("New email", newEmailLabel);
        }






        [Fact]
        public async Task Email_Page_All_Fields_Should_Be_Mandatory()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Email" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/Email");
            // Act
            await Page.FillAsync("input#Input_NewEmail", "");
            await Page.GetByRole(AriaRole.Button, new() { Name = "Change Email" }).ClickAsync();
            // Assert
            Assert.True(await Page.IsVisibleAsync("text=The New email field is required."));

        }







        [Fact]
        public async Task Email_Page_Should_Show_Error_For_Invalid_Email()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Email" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/Email");
            await Page.FillAsync("input#Input_NewEmail", "client");
            await Page.GetByRole(AriaRole.Button, new() { Name = "Change Email" }).ClickAsync();

            Assert.True(await Page.IsVisibleAsync("text=The New email field is not a valid e-mail address."));
        }
        //}





        [Fact]
        public async Task Email_Page_Should_Not_Save_The_Same_Email()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Email" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/Email");
            //Arrange
            await Page.FillAsync("input#Input_NewEmail", "client@gmail.com");
            //Act
            await Page.GetByRole(AriaRole.Button, new() { Name = "Change Email" }).ClickAsync();
            Assert.True(await Page.IsVisibleAsync("text=Your email is unchanged."));
        }





        [Fact]
        public async Task Email_Page_Should_Update_Email_For_Valid_Input()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Email" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/Email");
            //Arrange
            await Page.FillAsync("input#Input_NewEmail", "user@gmail.com");
            //Act
            await Page.GetByRole(AriaRole.Button, new() { Name = "Change Email" }).ClickAsync();
            Assert.True(await Page.IsVisibleAsync("text=Confirmation link to change email sent. Please check your email."));


        }





        [Fact]
        public async Task Send_Verification_Email_Link_Should_Work()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Email" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/Email");
            //Act
            await Page.GetByRole(AriaRole.Button, new() { Name = "Send verification email" }).ClickAsync();
            Assert.True(await Page.IsVisibleAsync("text=Verification email sent. Please check your email."));
        }
    }
}




