using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System.Threading.Tasks;
using Xunit;
using static System.Net.Mime.MediaTypeNames;

namespace PropEase.PlaywrightTests.Dashboard_Tests
{
    public class OwnerDashboardTests : IClassFixture<OwnerDashboardFixture>
    {
        private readonly OwnerDashboardFixture _ownerDashboardFixture;
        private readonly IPage Page;

        public OwnerDashboardTests(OwnerDashboardFixture ownerDashboardFixture)
        {
            Page = ownerDashboardFixture.Page;
        }





        [Fact]
        public async Task Dashboard_Page_Should_Display_Correct_Labels()
        {
            var heading1 = Page.Locator("div.mt-4 h4", new()
            {
                HasText = "Recent Properties"
            });

            string text1 = (await heading1.InnerTextAsync()).Trim();
            Assert.Equal("Recent Properties", text1);

            var heading2 = Page.Locator("div.mt-5 h4", new()
            {
                HasText = "Recent Messages"
            });

            string text2 = (await heading2.InnerTextAsync()).Trim();
            Assert.Equal("Recent Messages", text2);


        }






        [Fact]
        public async Task Dashboard_Page_Should_Display_Recent_Properties_Table_Headers()
        {
            var header1 = Page.Locator("div.mt-4 table thead tr th", new()
            {
                HasText = "Title"
            });
            string text1 = (await header1.InnerTextAsync()).Trim();
            Assert.Equal("Title", text1);
            var header2 = Page.Locator("div.mt-4 table thead tr th", new()
            {
                HasText = "Posted On"
            });
            string text2 = (await header2.InnerTextAsync()).Trim();
            Assert.Equal("Posted On", text2);

        }





        [Fact]
        public async Task Dashboard_Page_Should_Display_Recent_Messages_Table_Headers()
        {
            var header1 = Page.Locator("div#messages-section table thead tr th", new()
            {
                HasText = "Property"
            });
            string text1 = (await header1.InnerTextAsync()).Trim();
            Assert.Equal("Property", text1);
            var header2 = Page.Locator("div#messages-section table thead tr th", new()
            {
                HasText = "Message"
            });
            string text2 = (await header2.InnerTextAsync()).Trim();
            Assert.Equal("Message", text2);
            var header3 = Page.Locator("div#messages-section table thead tr th", new()
            {
                HasText = "Sent On"
            });
            string text3 = (await header3.InnerTextAsync()).Trim();
            Assert.Equal("Sent On", text3);

        }





        [Fact]
        public async Task Dashboard_Page_Recent_Properties_Table_Should_Have_Rows()
        {
            var rows = Page.Locator("div.mt-4 table tbody tr");
            int rowCount = await rows.CountAsync();
            Assert.True(rowCount > 0, "Recent Properties table should have at least one row.");
        }





        [Fact]
        public async Task Dashboard_Page_Recent_Messages_Table_Should_Have_Rows()
        {
            var rows = Page.Locator("div.mt-5 table tbody tr");
            int rowCount = await rows.CountAsync();
            Assert.True(rowCount > 0, "Recent Messages table should have at least one row.");
        }











        [Fact]
        public async Task Dashboard_Toggle_Should_Display_Correct_Labels()
        {
            await Page.GetByRole(AriaRole.Heading, new() { Name = "Total Properties Listed" }).ClickAsync();
            var heading1 = Page.Locator("div#properties-section h4", new()
            {
                HasText = "Your Properties"
            });

            string text1 = (await heading1.InnerTextAsync()).Trim();
            Assert.Equal("Your Properties", text1);

            var heading2 = Page.Locator("div.mt-5 h4", new()
            {
                HasText = "Your Messages"
            });

            string text2 = (await heading2.InnerTextAsync()).Trim();
            Assert.Equal("Your Messages", text2);


        }






        [Fact]
        public async Task Dashboard_Toggle_Should_Display_Your_Properties_Table_Headers()
        {
            await Page.GetByRole(AriaRole.Heading, new() { Name = "Total Properties Listed" }).ClickAsync();
            var header1 = Page.Locator("div#properties-section table thead tr th", new()
            {
                HasText = "Title"
            });
            string text1 = (await header1.InnerTextAsync()).Trim();
            Assert.Equal("Title", text1);
            var header2 = Page.Locator("div#properties-section table thead tr th", new()
            {
                HasText = "Posted On"
            });
            string text2 = (await header2.InnerTextAsync()).Trim();
            Assert.Equal("Posted On", text2);

        }





        [Fact]
        public async Task Dashboard_Toggle_Should_Display_Your_Messages_Table_Headers()
        {
            await Page.GetByRole(AriaRole.Heading, new() { Name = "Messages Received" }).ClickAsync();
            var header1 = Page.Locator("div#messages-section table thead tr th", new()
            {
                HasText = "Property"
            });
            string text1 = (await header1.InnerTextAsync()).Trim();
            Assert.Equal("Property", text1);
            var header2 = Page.Locator("div#messages-section table thead tr th", new()
            {
                HasText = "Message"
            });
            string text2 = (await header2.InnerTextAsync()).Trim();
            Assert.Equal("Message", text2);
            var header3 = Page.Locator("div#messages-section table thead tr th", new()
            {
                HasText = "Sent On"
            });
            string text3 = (await header3.InnerTextAsync()).Trim();
            Assert.Equal("Sent On", text3);

        }





        [Fact]
        public async Task Dashboard_Toggle_Your_Properties_Table_Should_Have_Rows()
        {
            await Page.GetByRole(AriaRole.Heading, new() { Name = "Total Properties Listed" }).ClickAsync();
            var rows = Page.Locator("div#properties-section table tbody");
            int rowCount = await rows.CountAsync();
            Assert.True(rowCount > 0, "Your Properties table should have at least one row.");
        }





        [Fact]
        public async Task Dashboard_Toggle_Your_Messages_Table_Should_Have_Rows()
        {
            await Page.GetByRole(AriaRole.Heading, new() { Name = "Messages Received" }).ClickAsync();
            var rows = Page.Locator("div#messages-section table tbody");
            int rowCount = await rows.CountAsync();
            Assert.True(rowCount > 0, "Your Messages table should have at least one row.");
        }
    }
}




