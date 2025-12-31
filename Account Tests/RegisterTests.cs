using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System.Threading.Tasks;
using Xunit;
using static System.Net.Mime.MediaTypeNames;

namespace PropEase.PlaywrightTests.Account_Tests
{
    public class RegisterTests : IClassFixture<RegisterPageFixture>
    {
        private readonly RegisterPageFixture _registerPageFixture;
        private readonly IPage Page;

        public RegisterTests(RegisterPageFixture registerPageFixture)
        {
            Page = registerPageFixture.Page;
        }

        [Fact]
        public async Task Register_Page_Should_Display_Correct_Placeholders()
        {
            //Act
            var fullnamePlaceholder = await Page.GetAttributeAsync("input#Input_FullName", "placeholder");
            var emailPlaceholder = await Page.GetAttributeAsync("input#Input_Email", "placeholder");
            var passwordPlaceholder = await Page.GetAttributeAsync("input#Input_Password", "placeholder");
            var confirmPasswordPlaceholder = await Page.GetAttributeAsync("input#Input_ConfirmPassword", "placeholder");
            var PhonePlaceholder = await Page.GetAttributeAsync("input#Input_PhoneNumber", "placeholder");
            var rolePlaceholder = await Page.GetAttributeAsync("select#Input_Role", "placeholder");
            var registerButtonText = await Page.InnerTextAsync("button#registerSubmit");

            //Assert
            Assert.Equal("full name", fullnamePlaceholder);
            Assert.Equal("name@example.com", emailPlaceholder);
            Assert.Equal("password", passwordPlaceholder);
            Assert.Equal("password", confirmPasswordPlaceholder);
            Assert.Equal("mobile number", PhonePlaceholder);
            Assert.Equal(null, rolePlaceholder);
            Assert.Equal("Register", registerButtonText);
        }





        [Fact]
        public async Task Register_Page_Should_Display_Correct_Labels()
        {
            //Act
            string fullnameLabel = await Page.Locator("label[for='Input_FullName']").InnerTextAsync();
            string emailLabel = await Page.Locator("label[for='Input_Email']").InnerTextAsync();
            string passwordLabel = await Page.Locator("label[for='Input_Password']").InnerTextAsync();
            string confirmPasswordLabel = await Page.Locator("label[for='Input_ConfirmPassword']").InnerTextAsync();
            string PhoneLabel = await Page.Locator("label[for='Input_PhoneNumber']").InnerTextAsync();
            string roleLabel = await Page.Locator("label[for='Input_Role']").InnerTextAsync();

            //Assert
            Assert.Equal("Full Name", fullnameLabel);
            Assert.Equal("Email", emailLabel);
            Assert.Equal("Password", passwordLabel);
            Assert.Equal("Confirm Password", confirmPasswordLabel);
            Assert.Equal("Mobile Number", PhoneLabel);
            Assert.Equal("Role", roleLabel);
        }





        [Fact]
        public async Task Register_Page_Should_Have_Correct_Role_Options()
        {
            //Act
            var roleOptions = await Page.Locator("select#Input_Role > option").AllInnerTextsAsync();
            //Assert
            Assert.Contains("-- Select Role --", roleOptions);
            Assert.Contains("Owner", roleOptions);
            Assert.Contains("Client", roleOptions);
        }





        [Fact]
        public async Task Register_Page_Should_Have_Login_Link()
        {
            //Act
            await Page.GetByRole(AriaRole.Link, new() { Name = "Login" }).ClickAsync();
            await Page.WaitForURLAsync("**/Identity/Account/Login");
            //Assert
            Assert.Contains("/Identity/Account/Login", Page.Url);
        }






        [Fact]
        public async Task Register_Page_All_Fields_Should_Be_Mandatory()
        {
            await Page.ClickAsync("button[Type='submit']");

            Assert.True(await Page.IsVisibleAsync("span[data-valmsg-for='Input.FullName']"));
            Assert.True(await Page.IsVisibleAsync("span[data-valmsg-for='Input.Email']"));
            Assert.True(await Page.IsVisibleAsync("span[data-valmsg-for='Input.Password']"));
            Assert.True(await Page.IsVisibleAsync("span[data-valmsg-for='Input.ConfirmPassword']"));
            Assert.True(await Page.IsVisibleAsync("span[data-valmsg-for='Input.PhoneNumber']"));
            Assert.True(await Page.IsVisibleAsync("span[data-valmsg-for='Input.Role']"));
        }





        [Fact]
        public async Task Register_Page_Should_Show_Error_For_Invalid_Email()
        {
            await Page.FillAsync("input#Input_Email", "invalidemail");
            await Page.ClickAsync("button[Type='submit']");
            Assert.True(await Page.IsVisibleAsync("span[data-valmsg-for='Input.Email']"));
            var errorMessage = await Page.InnerTextAsync("span[data-valmsg-for='Input.Email']");
            Assert.Equal("The Email field is not a valid e-mail address.", errorMessage);
        }





        [Fact]
        public async Task Register_Page_Should_Show_Error_For_Password_Mismatch()
        {
            await Page.FillAsync("input#Input_Password", "Password123!");
            await Page.FillAsync("input#Input_ConfirmPassword", "Password1234!");
            await Page.ClickAsync("button[Type='submit']");
            Assert.True(await Page.IsVisibleAsync("span[data-valmsg-for='Input.ConfirmPassword']"));
            var errorMessage = await Page.InnerTextAsync("span[data-valmsg-for='Input.ConfirmPassword']");
            Assert.Equal("The password and confirmation password do not match.", errorMessage);
        }





        [Fact]
        public async Task Register_Page_Should_Show_Error_For_Invalid_PhoneNumber()
        {
            await Page.FillAsync("input#Input_PhoneNumber", "12345");
            await Page.ClickAsync("button[Type='submit']");
            Assert.True(await Page.IsVisibleAsync("span[data-valmsg-for='Input.PhoneNumber']"));
            var errorMessage = await Page.InnerTextAsync("span[data-valmsg-for='Input.PhoneNumber']");
            Assert.Equal("The PhoneNumber field is not a valid phone number.", errorMessage);
        }






        [Fact]
        public async Task Register_Page_Should_Show_Error_For_Duplicate_Email()
        {
            //Arrange
            var existingEmail = "owner@gmail.com";
            await Page.FillAsync("input#Input_FullName", "Test User");
            await Page.FillAsync("input#Input_Email", existingEmail);
            await Page.FillAsync("input#Input_Password", "Password123!");
            await Page.FillAsync("input#Input_ConfirmPassword", "Password123!");
            await Page.FillAsync("input#Input_PhoneNumber", "1234567890");
            await Page.SelectOptionAsync("select#Input_Role", "Owner");
            //Act
            await Page.ClickAsync("button[Type='submit']");
            //Assert
            Assert.True(await Page.IsVisibleAsync("div.validation-summary-errors"));
            var errorMessage = await Page.InnerTextAsync("div.validation-summary-errors");
            Assert.Contains($"Username '{existingEmail}' is already taken.", errorMessage);
        }





        [Fact]
        public async Task Register_Page_Should_Register_User_Successfully()
        {
            //Arrange
            var uniqueEmail = $"user3@example.com";
            await Page.FillAsync("input#Input_FullName", "Test User");
            await Page.FillAsync("input#Input_Email", uniqueEmail);
            await Page.FillAsync("input#Input_Password", "Password123!");
            await Page.FillAsync("input#Input_ConfirmPassword", "Password123!");
            await Page.FillAsync("input#Input_PhoneNumber", "1234567890");
            await Page.SelectOptionAsync("select#Input_Role", "Client");
            //Act
            await Page.ClickAsync("button[Type='submit']");
            await Page.WaitForSelectorAsync(".swal2-popup");
            Assert.True(await Page.IsVisibleAsync("text=Registration Successful"));
            Assert.True(await Page.IsVisibleAsync("text=You can now log in to your account."));
        }





        [Fact]
        public async Task Registration_Success_Popup_GoToLogin_Button_Should_Redirect_To_Login()
        {
            //Arrange
            var uniqueEmail = $"user4@example.com";
            await Page.FillAsync("input#Input_FullName", "Test User");
            await Page.FillAsync("input#Input_Email", uniqueEmail);
            await Page.FillAsync("input#Input_Password", "Password123!");
            await Page.FillAsync("input#Input_ConfirmPassword", "Password123!");
            await Page.FillAsync("input#Input_PhoneNumber", "1234567890");
            await Page.SelectOptionAsync("select#Input_Role", "Client");
            //Act
            await Page.ClickAsync("button[Type='submit']");
            await Page.WaitForSelectorAsync(".swal2-popup");
            Assert.True(await Page.IsVisibleAsync("text=Registration Successful"));
            Assert.True(await Page.IsVisibleAsync("text=You can now log in to your account."));
            await Page.ClickAsync("button.swal2-confirm");
            await Page.WaitForURLAsync("**/Identity/Account/Login");
            Assert.Contains("/Identity/Account/Login", Page.Url);
        }





        [Fact]
        public async Task Password_Visiblity_Toggle_Icon_Should_Work()
        {
            //Arrange
            var passwordInput = Page.Locator("input#Input_Password");
            var toggleIcon = Page.Locator("span#togglePassword");
            //Act & Assert for Password field
            await passwordInput.FillAsync("Password123!");
            Assert.Equal("password", await passwordInput.GetAttributeAsync("type"));
            await toggleIcon.ClickAsync();
            Assert.Equal("text", await passwordInput.GetAttributeAsync("type"));
            await toggleIcon.ClickAsync();
            Assert.Equal("password", await passwordInput.GetAttributeAsync("type"));
            //Act & Assert for Confirm Password field
            var confirmPasswordInput = Page.Locator("input#Input_ConfirmPassword");
            var toggleConfirmIcon = Page.Locator("span#toggleConfirmPassword");
            await confirmPasswordInput.FillAsync("Password123!");
            Assert.Equal("password", await confirmPasswordInput.GetAttributeAsync("type"));
            await toggleConfirmIcon.ClickAsync();
            Assert.Equal("text", await confirmPasswordInput.GetAttributeAsync("type"));
            await toggleConfirmIcon.ClickAsync();
            Assert.Equal("password", await confirmPasswordInput.GetAttributeAsync("type"));

        }






        [Fact]
        public async Task Password_Should_Be_Of_Valid_Length()
        {
            //Arrange
            var uniqueEmail = $"user5@example.com";
            await Page.FillAsync("input#Input_FullName", "Test User");
            await Page.FillAsync("input#Input_Email", uniqueEmail);
            await Page.FillAsync("input#Input_Password", "P123");
            await Page.FillAsync("input#Input_ConfirmPassword", "P123");
            await Page.FillAsync("input#Input_PhoneNumber", "1234567890");
            await Page.SelectOptionAsync("select#Input_Role", "Client");
            //Act
            await Page.ClickAsync("button[Type='submit']");
            //Assert
            Assert.True(await Page.IsVisibleAsync("span[data-valmsg-for='Input.Password']"));
            var errorMessage = await Page.InnerTextAsync("span[data-valmsg-for='Input.Password']");
            Assert.Equal("The Password must be at least 6 and at max 100 characters long.", errorMessage);
        }




        [Fact]
        public async Task Password_Should_Contain_NonAlphaNumeric_Characters()
        {
            //Arrange
            var uniqueEmail = $"user5@gmail.com";
            await Page.FillAsync("input#Input_FullName", "Test User");
            await Page.FillAsync("input#Input_Email", uniqueEmail);
            await Page.FillAsync("input#Input_Password", "Password1");
            await Page.FillAsync("input#Input_ConfirmPassword", "Password1");
            await Page.FillAsync("input#Input_PhoneNumber", "1234567890");
            await Page.SelectOptionAsync("select#Input_Role", "Client");
            //Act
            await Page.ClickAsync("button[Type='submit']");
            //Assert
            
            Assert.True(await Page.IsVisibleAsync("div.validation-summary-errors"));
            var errorMessage = await Page.InnerTextAsync("div.validation-summary-errors");
            Assert.Contains("Passwords must have at least one non alphanumeric character.", errorMessage);
        }





        [Fact]
        public async Task Password_Should_Contain_Capital_Letters()
        {
            //Arrange
            var uniqueEmail = $"user5@gmail.com";
            await Page.FillAsync("input#Input_FullName", "Test User");
            await Page.FillAsync("input#Input_Email", uniqueEmail);
            await Page.FillAsync("input#Input_Password", "password@1");
            await Page.FillAsync("input#Input_ConfirmPassword", "password@1");
            await Page.FillAsync("input#Input_PhoneNumber", "1234567890");
            await Page.SelectOptionAsync("select#Input_Role", "Client");
            //Act
            await Page.ClickAsync("button[Type='submit']");
            //Assert

            Assert.True(await Page.IsVisibleAsync("div.validation-summary-errors"));
            var errorMessage = await Page.InnerTextAsync("div.validation-summary-errors");
            Assert.Contains("Passwords must have at least one uppercase ('A'-'Z').", errorMessage);
        }





        [Fact]
        public async Task Password_Should_Contain_Digits()
        {
            //Arrange
            var uniqueEmail = $"user5@gmail.com";
            await Page.FillAsync("input#Input_FullName", "Test User");
            await Page.FillAsync("input#Input_Email", uniqueEmail);
            await Page.FillAsync("input#Input_Password", "Password@");
            await Page.FillAsync("input#Input_ConfirmPassword", "Password@");
            await Page.FillAsync("input#Input_PhoneNumber", "1234567890");
            await Page.SelectOptionAsync("select#Input_Role", "Client");
            //Act
            await Page.ClickAsync("button[Type='submit']");
            //Assert

            Assert.True(await Page.IsVisibleAsync("div.validation-summary-errors"));
            var errorMessage = await Page.InnerTextAsync("div.validation-summary-errors");
            Assert.Contains("Passwords must have at least one digit ('0'-'9').", errorMessage);
        }




        [Fact]
        public async Task Password_Should_Contain_LowerCase_Letters()
        {
            //Arrange
            var uniqueEmail = $"user5@gmail.com";
            await Page.FillAsync("input#Input_FullName", "Test User");
            await Page.FillAsync("input#Input_Email", uniqueEmail);
            await Page.FillAsync("input#Input_Password", "PASSWORD@1");
            await Page.FillAsync("input#Input_ConfirmPassword", "PASSWORD@1");
            await Page.FillAsync("input#Input_PhoneNumber", "1234567890");
            await Page.SelectOptionAsync("select#Input_Role", "Client");
            //Act
            await Page.ClickAsync("button[Type='submit']");
            //Assert

            Assert.True(await Page.IsVisibleAsync("div.validation-summary-errors"));
            var errorMessage = await Page.InnerTextAsync("div.validation-summary-errors");
            Assert.Contains("Passwords must have at least one lowercase ('a'-'z').", errorMessage);
        }




        [Fact]
        public async Task Password_And_ConfirmPassword_Should_Be_Same()
        {
            //Arrange
            var uniqueEmail = $"user5@example.com";
            await Page.FillAsync("input#Input_FullName", "Test User");
            await Page.FillAsync("input#Input_Email", uniqueEmail);
            await Page.FillAsync("input#Input_Password", "Password@123");
            await Page.FillAsync("input#Input_ConfirmPassword", "Password#123");
            await Page.FillAsync("input#Input_PhoneNumber", "1234567890");
            await Page.SelectOptionAsync("select#Input_Role", "Client");
            //Act
            await Page.ClickAsync("button[Type='submit']");
            //Assert
            Assert.True(await Page.IsVisibleAsync("span[data-valmsg-for='Input.ConfirmPassword']"));
            var errorMessage = await Page.InnerTextAsync("span[data-valmsg-for='Input.ConfirmPassword']");
            Assert.Contains("The password and confirmation password do not match.", errorMessage);
        }
    }
}




