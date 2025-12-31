using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System.Threading.Tasks;
using Xunit;
using static System.Net.Mime.MediaTypeNames;

namespace PropEase.PlaywrightTests.Contact_Tests
{
    public class ContactTests : IClassFixture<ContactPageFixture>
    {
        private readonly ContactPageFixture _contactPageFixture;
        private readonly IPage Page;

        public ContactTests(ContactPageFixture contactPageFixture)
        {
            Page = contactPageFixture.Page;
        }

        [Fact]
        public async Task Contact_Page_Should_Display_Correct_Placeholders()
        {
            //Act
            var namePlaceholder = await Page.GetAttributeAsync("input#Name", "placeholder");
            var emailPlaceholder = await Page.GetAttributeAsync("input#Email", "placeholder");
            var subjectPlaceholder = await Page.GetAttributeAsync("input#Subject", "placeholder");
            var messagePlaceholder = await Page.GetAttributeAsync("textarea#Message", "placeholder");

            //Assert
            Assert.Equal("Enter your name here", namePlaceholder);
            Assert.Equal("Enter your email here", emailPlaceholder);
            Assert.Equal("Enter the subject here", subjectPlaceholder);
            Assert.Equal("Enter your message here", messagePlaceholder);
        }




        [Fact]
        public async Task Contact_Page_Should_Display_Correct_Labels()
        {
            //Act
            string nameLabel = await Page.Locator("label[for='Name']").InnerTextAsync();
            string emailLabel = await Page.Locator("label[for='Email']").InnerTextAsync();
            string subjectLabel = await Page.Locator("label[for='Subject']").InnerTextAsync();
            string messageLabel = await Page.Locator("label[for='Message']").InnerTextAsync();

            //Assert
            Assert.Equal("Name", nameLabel);
            Assert.Equal("Email", emailLabel);
            Assert.Equal("Subject", subjectLabel);
            Assert.Equal("Message", messageLabel);
        }






        [Fact]
        public async Task Contact_Page_All_Fields_Should_Be_Mandatory()
        {
            // Act
            await Page.GetByRole(AriaRole.Button, new() { Name = "Send Message" }).ClickAsync();

            // Assert
            Assert.True(await Page.IsVisibleAsync("text=The Name field is required."));
            Assert.True(await Page.IsVisibleAsync("text=The Email field is required."));
            Assert.True(await Page.IsVisibleAsync("text=The Subject field is required."));
            Assert.True(await Page.IsVisibleAsync("text=The Message field is required."));

        }







        [Fact]
        public async Task Contact_Page_Should_Show_Error_For_Invalid_Email()
        {
            await Page.FillAsync("input#Email", "invalidemail");
            await Page.GetByRole(AriaRole.Button, new() { Name = "Send Message" }).ClickAsync();

            Assert.True(await Page.IsVisibleAsync("text=The Email field is not a valid e-mail address."));
        }
        //}





        [Fact]
        public async Task Contact_Page_Should_Send_Message_Successfully()
        {
            //Arrange
            await Page.FillAsync("input#Name", "Client User");
            await Page.FillAsync("input#Email", "client@gmail.com");
            await Page.FillAsync("input#Subject", "Property Images");
            await Page.FillAsync("textarea#Message", "Please upload more images for the properties listed.");
            //Act
            await Page.GetByRole(AriaRole.Button, new() { Name = "Send Message" }).ClickAsync();
            Assert.True(await Page.IsVisibleAsync("text=Your message has been sent successfully!"));
        }

    }
}




