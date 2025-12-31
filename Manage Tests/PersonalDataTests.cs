using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System.Threading.Tasks;
using Xunit;
using Xunit.Sdk;
using static System.Net.Mime.MediaTypeNames;

namespace PropEase.PlaywrightTests.Manage_Tests
{
    public class PersonalDataTests : IClassFixture<AccountPageFixture>
    {
        private readonly AccountPageFixture _accountPageFixture;
        private readonly IPage Page;

        public PersonalDataTests(AccountPageFixture accountPageFixture)
        {
            Page = accountPageFixture.Page;
        }

        [Fact]
        public async Task Personal_Data_Page_Should_Download_Data_When_Clicked_On_Download_Button()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Personal Data" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/PersonalData");
            // Act
            
            // Assert
            var download = await Page.RunAndWaitForDownloadAsync(async () =>
            {
                await Page.GetByRole(AriaRole.Button, new() { Name = "Download Personal Data" }).ClickAsync();
            });

            Assert.EndsWith("PersonalData.json", download.SuggestedFilename);

        }






        [Fact]
        public async Task Personal_Data_Page_Should_Display_Correct_Labels()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Personal Data" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/PersonalData");
            //Act
            string personalDataLabel = await Page.Locator("h3").InnerTextAsync();
            string downloadButtonLabel = await Page.GetByRole(AriaRole.Button, new() { Name = "Download Personal Data" }).InnerTextAsync();
            string deleteButtonLabel = await Page.GetByRole(AriaRole.Link, new() { Name = "Delete Account" }).InnerTextAsync();
            //Assert
            Assert.Equal("Personal Data", personalDataLabel);
            Assert.Equal("⬇ Download Personal Data", downloadButtonLabel);
            Assert.Equal("🗑 Delete Account", deleteButtonLabel);
        }





        
        [Fact]
        public async Task Personal_Data_Page_Should_Successfully_Delete_Data()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Personal Data" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/PersonalData");

            // Act
            await Page.GetByRole(AriaRole.Link, new() { Name = "Delete Account" }).ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Manage/DeletePersonalData");
            await Page.FillAsync("input#Input_Password", "Client@123");
            await Page.Locator("form#delete-user button[type='submit']").ClickAsync();


            Page.Dialog += async (_, dialog) =>
            {
                Assert.Equal("Are you sure you want to permanently delete your account? This action cannot be undone.", dialog.Message);
                await dialog.AcceptAsync();
            };

            

            await Page.WaitForURLAsync("https://localhost:7298/");
            // Assert
            await Page.ClickAsync("text=Login");
            await Page.FillAsync("input#Input_Email", "client@gmail.com");
            await Page.FillAsync("input#Input_Password", "Client@123");
            await Page.ClickAsync("button#login-submit");
            var errorMessage = await Page.InnerTextAsync("div.validation-summary-errors");
            Assert.Contains("Invalid login attempt.", errorMessage);
        }
    }
}




