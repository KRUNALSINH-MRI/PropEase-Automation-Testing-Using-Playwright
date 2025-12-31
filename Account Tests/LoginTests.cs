using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System.Threading.Tasks;
using Xunit;
using static System.Net.Mime.MediaTypeNames;

namespace PropEase.PlaywrightTests.Account_Tests
{
    public class LoginTests : IClassFixture<LoginPageFixture>
    {
        private readonly LoginPageFixture _loginPageFixture;
        private readonly IPage Page;

        public LoginTests(LoginPageFixture loginPageFixture)
        {
            Page = loginPageFixture.Page;
        }

        [Fact]
        public async Task Login_Page_Should_Display_Correct_Placeholders()
        {
            //Act
            var emailPlaceholder = await Page.GetAttributeAsync("input#Input_Email", "placeholder");
            var passwordPlaceholder = await Page.GetAttributeAsync("input#Input_Password", "placeholder");
            var loginButtonText = await Page.InnerTextAsync("button#login-submit");

            //Assert
            Assert.Equal("username", emailPlaceholder);
            Assert.Equal("password", passwordPlaceholder);
            Assert.Equal("Log in", loginButtonText);
        }





        [Fact]
        public async Task Login_Page_Should_Display_Correct_Labels()
        {
            //Act
            string emailLabel = await Page.Locator("label[for='Input_Email']").InnerTextAsync();
            string passwordLabel = await Page.Locator("label[for='Input_Password']").InnerTextAsync();
            string rememberMeLabel = await Page.Locator("label[for='Input_RememberMe']").InnerTextAsync();

            //Assert
            Assert.Equal("Email or Mobile Number", emailLabel);
            Assert.Equal("Password", passwordLabel);
            Assert.Equal(" Remember me?", rememberMeLabel);
        }





        [Fact]
        public async Task Login_Page_Should_Have_Register_Link()
        {
            //Act
            await Page.RunAndWaitForNavigationAsync(async () =>
            {
                await Page.GetByRole(AriaRole.Link, new() { Name = "Register" }).ClickAsync();
            });
            //Assert
            Assert.Contains("/Identity/Account/Register", Page.Url);
        }






        [Fact]
        public async Task Login_Page_All_Fields_Should_Be_Mandatory()
        {
            await Page.ClickAsync("button[Type='submit']");

            Assert.True(await Page.IsVisibleAsync("span[data-valmsg-for='Input.Email']"));
            Assert.True(await Page.IsVisibleAsync("span[data-valmsg-for='Input.Password']"));
        }





        [Fact]
        public async Task Login_Page_Should_Show_Error_For_Invalid_Email()
        {
            await Page.FillAsync("input#Input_Email", "invalidemail");
            await Page.FillAsync("input#Input_Password", "Password123!");
            await Page.ClickAsync("button[Type='submit']");

            Assert.True(await Page.IsVisibleAsync("div.validation-summary-errors"));
            var errorMessage = await Page.InnerTextAsync("div.validation-summary-errors");
            Assert.Contains("Invalid login attempt.", errorMessage);
        }





        [Fact]
        public async Task Login_Page_Should_Show_Error_For_Incorrect_Password()
        {
            await Page.FillAsync("input#Input_Email", "owner@gmail.com");
            await Page.FillAsync("input#Input_Password", "Password123!");
            await Page.ClickAsync("button[Type='submit']");
            Assert.True(await Page.IsVisibleAsync("div.validation-summary-errors"));
            var errorMessage = await Page.InnerTextAsync("div.validation-summary-errors");
            Assert.Contains("Invalid login attempt.", errorMessage);
        }





        [Fact]
        public async Task Login_Page_Should_Show_Error_For_Invalid_PhoneNumber()
        {
            await Page.FillAsync("input#Input_Email", "12345");
            await Page.FillAsync("input#Input_Password", "User@10!");
            await Page.ClickAsync("button[Type='submit']"); 
            Assert.True(await Page.IsVisibleAsync("div.validation-summary-errors"));
            var errorMessage = await Page.InnerTextAsync("div.validation-summary-errors");
            Assert.Contains("Invalid login attempt.", errorMessage);
        }





        [Fact]
        public async Task Login_Page_Should_Login_User_Successfully()
        {
            //Arrange
            var uniqueEmail = $"user10@example.com";
            await Page.FillAsync("input#Input_Email", uniqueEmail);
            await Page.FillAsync("input#Input_Password", "User@10");
            //Act
            await Page.ClickAsync("button[Type='submit']");
            Assert.True(await Page.IsVisibleAsync("text=Logout"));
        }





        [Fact]
        public async Task Login_Success_Should_Redirect_To_PropertyPage()
        {
            //Arrange
            var uniqueEmail = $"user10@example.com";
            await Page.FillAsync("input#Input_Email", uniqueEmail);
            await Page.FillAsync("input#Input_Password", "User@10");
            //Act
            await Page.ClickAsync("button[Type='submit']");
            Assert.True(await Page.IsVisibleAsync("text=Logout"));
            await Page.WaitForURLAsync("**/Properties");
            Assert.Contains("/Properties", Page.Url);
        }



        [Fact]
        public async Task Login_Success_Should_Redirect_To_LandingPage()
        {
            //Arrange
            var uniqueEmail = $"client@gmail.com";
            await Page.FillAsync("input#Input_Email", uniqueEmail);
            await Page.FillAsync("input#Input_Password", "Client@123");
            //Act
            await Page.ClickAsync("button[Type='submit']");
            Assert.True(await Page.IsVisibleAsync("text=Logout"));
            await Page.WaitForURLAsync("**/Home/Index");
            Assert.Contains("/Home/Index", Page.Url);
        }





        [Fact]
        public async Task Login_Success_Should_Redirect_To_DashboardPage()
        {
            //Arrange
            var uniqueEmail = $"admin@propease.com";
            await Page.FillAsync("input#Input_Email", uniqueEmail);
            await Page.FillAsync("input#Input_Password", "Admin@123");
            //Act
            await Page.ClickAsync("button[Type='submit']");
            //await Page.WaitForURLAsync("**/Identity/Account/LoginWith2fa");
            await Page.FillAsync("input#Input_TwoFactorCode", "954655");
            await Page.ClickAsync("button[Type='submit']");
            await Page.WaitForURLAsync("**/");
            Assert.Contains("/", Page.Url);
            Assert.True(await Page.IsVisibleAsync("text=Logout"));
        }





        [Fact]
        public async Task Logout_Success_Should_Redirect_To_LandingPage()
        {
            var uniqueEmail = $"user10@example.com";
            await Page.FillAsync("input#Input_Email", uniqueEmail);
            await Page.FillAsync("input#Input_Password", "User@10");
            //Act
            await Page.ClickAsync("button[Type='submit']");
            Assert.True(await Page.IsVisibleAsync("text=Logout"));
            await Page.WaitForURLAsync("**/Properties");
            Assert.Contains("/Properties", Page.Url);
            await Page.ClickAsync("text=Logout");
            await Page.WaitForURLAsync("**/");
            Assert.True(await Page.IsVisibleAsync("text=Login"));
            Assert.Contains("/", Page.Url);

        }

    }
}




