using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System.Threading.Tasks;
using Xunit;
using static System.Net.Mime.MediaTypeNames;

namespace PropEase.PlaywrightTests.Manage_Tests
{
    public class ChangePasswordTests : IClassFixture<AccountPageFixture>
    {
        private readonly AccountPageFixture _accountPageFixture;
        private readonly IPage Page;

        public ChangePasswordTests(AccountPageFixture accountPageFixture)
        {
            Page = accountPageFixture.Page;
        }

        [Fact]
        public async Task PasswordChange_Page_Should_Display_Correct_Placeholders()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Password" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/ChangePassword");

            var oldPasswordInput = Page.Locator("input#Input_OldPassword");
            var oldPasswordPlaceholder = await oldPasswordInput.GetAttributeAsync("placeholder");
            Assert.Equal("Enter your old password", oldPasswordPlaceholder);

            var newPasswordInput = Page.Locator("input#Input_NewPassword");
            var newPasswordPlaceholder = await newPasswordInput.GetAttributeAsync("placeholder");
            Assert.Equal("Enter your new password", newPasswordPlaceholder);

            var confirmNewPasswordInput = Page.Locator("input#Input_ConfirmPassword");
            var confirmNewPasswordPlaceholder = await confirmNewPasswordInput.GetAttributeAsync("placeholder");
            Assert.Equal("Confirm your new password", confirmNewPasswordPlaceholder);
        }




        [Fact]
        public async Task PasswordChange_Page_Should_Display_Correct_Labels()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Password" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/ChangePassword");
            //Act
            string oldPasswordLabel = await Page.Locator("label[for='Input_OldPassword']").InnerTextAsync();
            string newPasswordLabel = await Page.Locator("label[for='Input_NewPassword']").InnerTextAsync();
            string confirmPasswordLabel = await Page.Locator("label[for='Input_ConfirmPassword']").InnerTextAsync();

            //Assert
            Assert.Equal("Current password", oldPasswordLabel);
            Assert.Equal("New password", newPasswordLabel);
            Assert.Equal("Confirm new password", confirmPasswordLabel);
        }






        [Fact]
        public async Task ChangePassword_Page_All_Fields_Should_Be_Mandatory()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Password" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/ChangePassword");
            // Act
            await Page.GetByRole(AriaRole.Button, new() { Name = "Update Password" }).ClickAsync();
            // Assert
            Assert.True(await Page.IsVisibleAsync("text=The Current password field is required."));
            Assert.True(await Page.IsVisibleAsync("text=The New password field is required."));

        }






        [Fact]
        public async Task ChangePassword_Page_Should_Show_Error_For_Incorrect_Old_Password()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Password" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/ChangePassword");
            //Arrange
            await Page.FillAsync("input#Input_OldPassword", "Client123");
            await Page.FillAsync("input#Input_NewPassword", "NewPassword@123");
            await Page.FillAsync("input#Input_ConfirmPassword", "NewPassword@123");
            //Act
            await Page.GetByRole(AriaRole.Button, new() { Name = "Update Password" }).ClickAsync();
            Assert.True(await Page.IsVisibleAsync("text=Incorrect password."));
        }






        [Fact]
        public async Task ChangePassword_Page_Should_Show_Error_For_Password_Mismatch()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Password" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/ChangePassword");
            //Arrange
            await Page.FillAsync("input#Input_OldPassword", "Client@123");
            await Page.FillAsync("input#Input_NewPassword", "NewPassword@123");
            await Page.FillAsync("input#Input_ConfirmPassword", "DifferentPassword@123");
            //Act
            await Page.GetByRole(AriaRole.Button, new() { Name = "Update Password" }).ClickAsync();
            Assert.True(await Page.IsVisibleAsync("text=The new password and confirmation password do not match."));
        }






        [Fact]
        public async Task ChangePassword_Page_Should_Update_Password_For_Valid_Input()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Password" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/ChangePassword");
            //Arrange
            await Page.FillAsync("input#Input_OldPassword", "NewPassword@123");
            await Page.FillAsync("input#Input_NewPassword", "Client@123");
            await Page.FillAsync("input#Input_ConfirmPassword", "Client@123");
            //Act
            await Page.GetByRole(AriaRole.Button, new() { Name = "Update Password" }).ClickAsync();
            Assert.True(await Page.IsVisibleAsync("text=Your password has been changed."));
        }






        [Fact]
        public async Task ChangePassword_Page_Should_Enforce_Password_Strength()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Password" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/ChangePassword");
            //Arrange
            await Page.FillAsync("input#Input_OldPassword", "Client@123");
            await Page.FillAsync("input#Input_NewPassword", "weak");
            await Page.FillAsync("input#Input_ConfirmPassword", "weak");
            //Act
            await Page.GetByRole(AriaRole.Button, new() { Name = "Update Password" }).ClickAsync();
            Assert.True(await Page.IsVisibleAsync("text=The New password must be at least 6 and at max 100 characters long."));
        }






        [Fact]
        public async Task ChangePassword_Page_Should_Not_Allow_Same_As_Old_Password()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Password" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/ChangePassword");
            //Arrange
            await Page.FillAsync("input#Input_OldPassword", "Client@123");
            await Page.FillAsync("input#Input_NewPassword", "Client@123");
            await Page.FillAsync("input#Input_ConfirmPassword", "Client@123");
            //Act
            await Page.GetByRole(AriaRole.Button, new() { Name = "Update Password" }).ClickAsync();
            Assert.True(await Page.IsVisibleAsync("text=The new password cannot be the same as the old password."));
        }






        
        [Fact]
        public async Task ChangePassword_Page_Should_Require_Complex_Password()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Password" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/ChangePassword");
            //Arrange
            await Page.FillAsync("input#Input_OldPassword", "Client@123");
            await Page.FillAsync("input#Input_NewPassword", "client@123");
            await Page.FillAsync("input#Input_ConfirmPassword", "client@123");
            //Act
            await Page.GetByRole(AriaRole.Button, new() { Name = "Update Password" }).ClickAsync();
            Assert.True(await Page.IsVisibleAsync("text=Passwords must have at least one uppercase ('A'-'Z')."));
        }






        [Fact]
        public async Task ChangePassword_Page_Should_Require_Numeric_In_Password()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Password" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/ChangePassword");
            //Arrange
            await Page.FillAsync("input#Input_OldPassword", "Client@123");
            await Page.FillAsync("input#Input_NewPassword", "Client@abc");
            await Page.FillAsync("input#Input_ConfirmPassword", "Client@abc");
            //Act
            await Page.GetByRole(AriaRole.Button, new() { Name = "Update Password" }).ClickAsync();
            Assert.True(await Page.IsVisibleAsync("text=Passwords must have at least one digit ('0'-'9')."));
        }






        [Fact]
        public async Task ChangePassword_Page_Should_Require_Special_Character_In_Password()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Password" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/ChangePassword");
            //Arrange
            await Page.FillAsync("input#Input_OldPassword", "Client@123");
            await Page.FillAsync("input#Input_NewPassword", "Client1234");
            await Page.FillAsync("input#Input_ConfirmPassword", "Client1234");
            //Act
            await Page.GetByRole(AriaRole.Button, new() { Name = "Update Password" }).ClickAsync();
            Assert.True(await Page.IsVisibleAsync("text=Passwords must have at least one non alphanumeric character."));
        }

        
    }
}




