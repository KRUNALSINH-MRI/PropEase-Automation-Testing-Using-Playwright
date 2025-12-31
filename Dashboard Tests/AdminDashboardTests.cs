using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System.Threading.Tasks;
using Xunit;
using static System.Net.Mime.MediaTypeNames;

namespace PropEase.PlaywrightTests.Dashboard_Tests
{
    public class AdminDashboardTests : IClassFixture<AdminDashboardFixture>
    {
        private readonly OwnerDashboardFixture _adminDashboardFixture;
        private readonly IPage Page;

        public AdminDashboardTests(AdminDashboardFixture adminDashboardFixture)
        {
            Page = adminDashboardFixture.Page;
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
                HasText = "Recent Contact Messages"
            });

            string text2 = (await heading2.InnerTextAsync()).Trim();
            Assert.Equal("Recent Contact Messages", text2);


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
                HasText = "Owner"
            });
            string text2 = (await header2.InnerTextAsync()).Trim();
            Assert.Equal("Owner", text2);
            var header3 = Page.Locator("div.mt-4 table thead tr th", new()
            {
                HasText = "Created Date"
            });
            string text3 = (await header3.InnerTextAsync()).Trim();
            Assert.Equal("Created Date", text3);

        }





        [Fact]
        public async Task Dashboard_Page_Should_Display_Recent_Contact_Messages_Table_Headers()
        {
            var header1 = Page.Locator("div#messages-section table thead tr th", new()
            {
                HasText = "Name"
            });
            string text1 = (await header1.InnerTextAsync()).Trim();
            Assert.Equal("Name", text1);
            var header2 = Page.Locator("div#messages-section table thead tr th", new()
            {
                HasText = "Email"
            });
            string text2 = (await header2.InnerTextAsync()).Trim();
            Assert.Equal("Email", text2);
            var header3 = Page.Locator("div#messages-section table thead tr th", new()
            {
                HasText = "Subject"
            });
            string text3 = (await header3.InnerTextAsync()).Trim();
            Assert.Equal("Subject", text3);
            var header4 = Page.Locator("div#messages-section table thead tr th", new()
            {
                HasText = "Received At"
            });
            string text4 = (await header4.InnerTextAsync()).Trim();
            Assert.Equal("Received At", text4);

        }





        [Fact]
        public async Task Dashboard_Page_Recent_Properties_Table_Should_Have_Rows()
        {
            var rows = Page.Locator("div.mt-4 table tbody tr");
            int rowCount = await rows.CountAsync();
            Assert.True(rowCount > 0 && rowCount <= 5, "Recent Properties table should have at least one row.");
        }





        [Fact]
        public async Task Dashboard_Page_Recent_Contact_Messages_Table_Should_Have_Rows()
        {
            var table = Page
            .GetByRole(AriaRole.Heading, new() { Name = "Recent Contact Messages" })
            .Locator("..")
            .Locator("table");

            var rows = table.Locator("tbody tr");

            await rows.First.WaitForAsync();
            int rowCount = await rows.CountAsync();

            Assert.InRange(rowCount, 1, 5);
        }











        [Fact]
        public async Task Dashboard_Toggle_Should_Display_Correct_Labels()
        {
            // TOTAL PROPERTIES
            var totalPropertiesCard = Page
                .Locator(".dashboard-card")
                .Filter(new() { HasText = "Total Properties" });

            await totalPropertiesCard.ClickAsync();

            var tpHeading = Page.Locator(".dashboard-card h5", new()
            {
                HasText = "Total Properties"
            });

            Assert.Equal("Total Properties", (await tpHeading.InnerTextAsync()).Trim());

            // MESSAGES
            var messagesCard = Page
                .Locator(".dashboard-card")
                .Filter(new() { HasText = "Messages" });

            await messagesCard.ClickAsync();

            var messagesHeading = Page.Locator(".dashboard-card h5", new()
            {
                HasText = "Messages"
            });

            Assert.Equal("Messages", (await messagesHeading.InnerTextAsync()).Trim());

            // TOTAL USERS
            var totalUsersCard = Page
                .Locator(".dashboard-card")
                .Filter(new() { HasText = "Total Users" });

            await totalUsersCard.ClickAsync();

            var usersHeading = Page.Locator(".dashboard-card h5", new()
            {
                HasText = "Total Users"
            });

            Assert.Equal("Total Users", (await usersHeading.InnerTextAsync()).Trim());

            // OWNERS
            var ownersCard = Page
                .Locator(".dashboard-card")
                .Filter(new() { HasText = "Owners" });

            await ownersCard.ClickAsync();

            var ownersHeading = Page.Locator(".dashboard-card h5", new()
            {
                HasText = "Owners"
            });

            Assert.Equal("Owners", (await ownersHeading.InnerTextAsync()).Trim());
        }







        [Fact]
        public async Task Dashboard_Toggle_Should_Display_All_Properties_Table_Headers()
        {
            await Page.GetByRole(AriaRole.Heading, new() { Name = "Total Properties" }).ClickAsync();
            var header1 = Page.Locator("div#properties-section table thead tr th", new()
            {
                HasText = "Title"
            });
            string text1 = (await header1.InnerTextAsync()).Trim();
            Assert.Equal("Title", text1);
            var header2 = Page.Locator("div#properties-section table thead tr th", new()
            {
                HasText = "Owner"
            });
            string text2 = (await header2.InnerTextAsync()).Trim();
            Assert.Equal("Owner", text2);
            var header3 = Page.Locator("div#properties-section table thead tr th", new()
            {
                HasText = "Created Date"
            });
            string text3 = (await header3.InnerTextAsync()).Trim();
            Assert.Equal("Created Date", text3);

        }





        [Fact]
        public async Task Dashboard_Toggle_Should_Display_All_Messages_Table_Headers()
        {
            // Click Messages dashboard card (NOT heading)
            var messagesCard = Page
                .Locator(".dashboard-card")
                .Filter(new() { HasText = "Messages" });

            await messagesCard.ClickAsync();

            // Scope to messages table
            var tableHeaders = Page.Locator("#messages-section table thead tr th");

            // Wait for table to be visible
            await tableHeaders.First.WaitForAsync();

            // Assert headers
            Assert.Equal("Name", (await tableHeaders.Nth(0).InnerTextAsync()).Trim());
            Assert.Equal("Email", (await tableHeaders.Nth(1).InnerTextAsync()).Trim());
            Assert.Equal("Subject", (await tableHeaders.Nth(2).InnerTextAsync()).Trim());
            Assert.Equal("Received At", (await tableHeaders.Nth(3).InnerTextAsync()).Trim());
        }







        [Fact]
        public async Task Dashboard_Toggle_Should_Display_All_Users_Table_Headers()
        {
            await Page.GetByRole(AriaRole.Heading, new() { Name = "Total Users" }).ClickAsync();
            var header1 = Page.Locator("div#users-section table thead tr th", new()
            {
                HasText = "Full Name"
            });
            string text1 = (await header1.InnerTextAsync()).Trim();
            Assert.Equal("Full Name", text1);
            var header2 = Page.Locator("div#users-section table thead tr th", new()
            {
                HasText = "Email"
            });
            string text2 = (await header2.InnerTextAsync()).Trim();
            Assert.Equal("Email", text2);
            var header3 = Page.Locator("div#users-section table thead tr th", new()
            {
                HasText = "Phone"
            });
            string text3 = (await header3.InnerTextAsync()).Trim();
            Assert.Equal("Phone", text3);

        }





        [Fact]
        public async Task Dashboard_Toggle_Should_Display_All_Owners_Table_Headers()
        {
            await Page.GetByRole(AriaRole.Heading, new() { Name = "Owners" }).ClickAsync();
            var header1 = Page.Locator("div#owners-section table thead tr th", new()
            {
                HasText = "Full Name"
            });
            string text1 = (await header1.InnerTextAsync()).Trim();
            Assert.Equal("Full Name", text1);
            var header2 = Page.Locator("div#owners-section table thead tr th", new()
            {
                HasText = "Email"
            });
            string text2 = (await header2.InnerTextAsync()).Trim();
            Assert.Equal("Email", text2);
            var header3 = Page.Locator("div#owners-section table thead tr th", new()
            {
                HasText = "Phone"
            });
            string text3 = (await header3.InnerTextAsync()).Trim();
            Assert.Equal("Phone", text3);

        }






        [Fact]
        public async Task Dashboard_Toggle_All_Properties_Table_Should_Have_Rows()
        {
            await Page.GetByRole(AriaRole.Heading, new() { Name = "Total Properties" }).ClickAsync();
            var rows = Page.Locator("div#properties-section table tbody");
            int rowCount = await rows.CountAsync();
            Assert.True(rowCount > 0, "Your Properties table should have at least one row.");
        }




        [Fact]
        public async Task Dashboard_Toggle_All_Messages_Table_Should_Have_Rows()
        {
            // Click Messages dashboard card
            var messagesCard = Page
                .Locator(".dashboard-card")
                .Filter(new() { HasText = "Messages" });

            await messagesCard.ClickAsync();

            // Locate table rows
            var rows = Page.Locator("#messages-section table tbody tr");

            // Wait until at least one row is rendered
            await rows.First.WaitForAsync();

            int rowCount = await rows.CountAsync();

            Assert.True(
                rowCount > 0,
                $"Your Messages table should have at least one row, but found {rowCount}"
            );
        }






        [Fact]
        public async Task Dashboard_Toggle_All_Users_Table_Should_Have_Rows()
        {
            await Page.GetByRole(AriaRole.Heading, new() { Name = "Total Users" }).ClickAsync();
            var rows = Page.Locator("div#users-section table tbody");
            int rowCount = await rows.CountAsync();
            Assert.True(rowCount > 0, "Your users table should have at least one row.");
        }






        [Fact]
        public async Task Dashboard_Toggle_All_Owners_Table_Should_Have_Rows()
        {
            await Page.GetByRole(AriaRole.Heading, new() { Name = "Owners" }).ClickAsync();
            var rows = Page.Locator("div#owners-section table tbody");
            int rowCount = await rows.CountAsync();
            Assert.True(rowCount > 0, "Your owners table should have at least one row.");
        }

    }
}




