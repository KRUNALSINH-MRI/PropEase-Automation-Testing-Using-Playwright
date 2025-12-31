using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System.Threading.Tasks;
using System.Xml.Schema;
using Xunit;
using static System.Net.Mime.MediaTypeNames;

namespace PropEase.PlaywrightTests.Message_Tests
{
    public class MessageTests : IClassFixture<MessagePageFixture>
    {
        private readonly MessagePageFixture _messagePageFixture;
        private readonly IPage Page;

        public MessageTests(MessagePageFixture messagePageFixture)
        {
            Page = messagePageFixture.Page;
        }

        [Fact]
        public async Task Message_Page_Should_Display_Correct_Placeholders()
        {
            // Arrange - ensure navigation completed
            var propertyInput = Page.Locator("input[readonly]");
            await propertyInput.WaitForAsync();

            Assert.Equal("Alak's PG", await propertyInput.InputValueAsync());


            // Ensure element exists before reading attribute
            var messageTextarea = Page.Locator("textarea[name='Message']");
            await messageTextarea.WaitForAsync();

            // Act
            var placeholder = await messageTextarea.GetAttributeAsync("placeholder");

            // Assert
            Assert.Equal("Type your message here", placeholder);
        }






        [Fact]
        public async Task Message_Page_Should_Display_Correct_Labels()
        {
            // Arrange
            await Page.WaitForURLAsync("**/Messages/ContactOwner/**");

            // Act
            var propertyLabel = Page.Locator("label.form-label", new()
            {
                HasText = "Property"
            });
            await propertyLabel.WaitForAsync();

            var messageLabel = Page.Locator("label.form-label", new()
            {
                HasText = "Your Message"
            });
            await messageLabel.WaitForAsync();

            // Assert
            Assert.True(await propertyLabel.IsVisibleAsync());
            Assert.True(await messageLabel.IsVisibleAsync());
        }







        [Fact]
        public async Task Message_Field_Should_Be_Marked_As_Required()
        {
            // Arrange

            var messageTextarea = Page.Locator("textarea[name='Message']");
            await messageTextarea.WaitForAsync();

            // Act
            var isRequired = await messageTextarea.GetAttributeAsync("required");

            // Assert
            Assert.NotNull(isRequired);
        }





        [Fact]
        public async Task Contact_Page_Should_Send_Message_Successfully()
        {
            //Arrange
            await Page.FillAsync("textarea#Message", "Please upload more images for the properties listed.");
            //Act
            await Page.GetByRole(AriaRole.Button, new() { Name = "Send Message" }).ClickAsync();
            Assert.True(await Page.IsVisibleAsync("text=Your message has been sent to the owner!"));
        }

    }
}




