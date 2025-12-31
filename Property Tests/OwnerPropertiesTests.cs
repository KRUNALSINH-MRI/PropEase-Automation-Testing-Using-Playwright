using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System.Threading.Tasks;
using System.Xml.Schema;
using Xunit;
using static System.Net.Mime.MediaTypeNames;

namespace PropEase.PlaywrightTests.Property_Tests
{
    public class OwnerPropertiesTests : IClassFixture<OwnerPropertyPageFixture>
    {
        private readonly MessagePageFixture _ownerPropertyPageFixture;
        private readonly IPage Page;

        public OwnerPropertiesTests(OwnerPropertyPageFixture ownerPropertyPageFixture)
        {
            Page = ownerPropertyPageFixture.Page;
        }


        [Fact]
        public async Task Owner_Should_Be_Able_To_View_All_Properties_List()
        {

            // Page heading
            var heading = Page.Locator("h2", new() { HasText = "Explore Properties" });
            Assert.True(await heading.IsVisibleAsync());

            // Property cards
            var propertyCards = Page.Locator(".property-card");
            await propertyCards.First.WaitForAsync();

            int count = await propertyCards.CountAsync();
            Assert.True(count > 0, $"Expected properties, but found {count}");
        }





        [Fact]
        public async Task Property_Card_Should_Display_Basic_Details()
        {

            var firstCard = Page.Locator(".property-card").First;

            //Image
            Assert.True(await firstCard.Locator(".card-img-top").IsVisibleAsync());

            // Title
            Assert.True(await firstCard.Locator(".card-title").IsVisibleAsync());

            // Address / City
            Assert.True(await firstCard.Locator("p.mb-2").First.IsVisibleAsync());

            // Property Type
            Assert.True(await firstCard.Locator(".bg-secondary").IsVisibleAsync());

            // Furnished Type
            Assert.True(await firstCard.Locator(".bg-info").IsVisibleAsync());

            // BHK Type
            Assert.True(await firstCard.Locator(".bg-success").IsVisibleAsync());

            // Listed On
            Assert.True(await firstCard.GetByText("Listed on: ").IsVisibleAsync());

            // Listed By
            Assert.True(await firstCard.GetByText("Owner: ").IsVisibleAsync());

            // Price
            Assert.True(await firstCard.GetByText("₹").IsVisibleAsync());

            // Area
            Assert.True(await firstCard.GetByText("sq.ft").IsVisibleAsync());

            // Sell 
            Assert.True(await firstCard.Locator(".position-absolute").IsVisibleAsync());
        }





        [Fact]
        public async Task Property_Card_Should_Display_Action_Buttons()
        {

            var firstCard = Page.Locator(".property-card").First;

            // Details
            Assert.True(
                await firstCard.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).IsVisibleAsync()
            );

            // Contact
            Assert.True(
                await firstCard.GetByRole(AriaRole.Link, new() { Name = "📩 Contact" }).IsVisibleAsync()
            );

            // Wishlist
            Assert.True(
                await firstCard.GetByRole(AriaRole.Button, new() { Name = "❤️ Add" }).IsVisibleAsync()
            );
        }





        [Fact]
        public async Task Owner_Should_Be_Able_To_Open_Property_Details()
        { 
            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();

            await Page.WaitForURLAsync("**/Properties/Details/**");

            Assert.Contains("/Properties/Details/", Page.Url);
        }







        [Fact]
        public async Task Owner_Should_Be_Able_To_Open_Contact_Owner_Page()
        { 
            await Page.GetByRole(AriaRole.Link, new() { Name = "📩 Contact" }).First.ClickAsync();

            await Page.WaitForURLAsync("**/Messages/ContactOwner/**");

            Assert.Contains("/Messages/ContactOwner/", Page.Url);
        }






        [Fact]
        public async Task Wishlist_Button_Should_Toggle_Text()
        {

            var wishlistButton = Page.Locator(".btn-wishlist").First;

            string initialText = (await wishlistButton.InnerTextAsync()).Trim();
            Assert.Equal("❤️ Add", initialText);

            await wishlistButton.ClickAsync();

            // Small wait for JS toggle
            await Page.WaitForTimeoutAsync(500);

            string updatedText = (await wishlistButton.InnerTextAsync()).Trim();
            Assert.Equal("❤️ Added", updatedText);
        }





        [Fact]
        public async Task Property_Card_Should_Show_Image_Or_No_Image_Text()
        {

            var firstCard = Page.Locator(".property-card").First;

            bool hasImage = await firstCard.Locator("img.card-img-top").IsVisibleAsync();
            bool hasNoImageText = await firstCard.GetByText("No Image").IsVisibleAsync();

            Assert.True(hasImage || hasNoImageText, "Property should show image or 'No Image'");
        }





        [Fact]
        public async Task Owner_Should_Be_Able_To_Go_Back_From_Property_Details()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Back to List" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties");
            Assert.Contains("/Properties", Page.Url);

        }





        [Fact]
        public async Task Owner_Should_Be_Able_To_Go_The_Edit_Page()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Edit/**");
            Assert.Contains("/Properties/Edit", Page.Url);

        }





        [Fact]
        public async Task Owner_Should_Be_Able_To_Go_Back_From_The_Edit_Page()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Edit/**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Back to List" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties");
            Assert.Contains("/Properties", Page.Url);

        }





        [Fact]
        public async Task Owner_Should_Be_Able_To_Delete_The_Property()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            await Page.GetByRole(AriaRole.Button, new() { Name = "Delete" }).First.ClickAsync();
            await Page.GetByRole(AriaRole.Button, new() { Name = "Yes, Delete" }).ClickAsync();
            await Page.WaitForURLAsync("**/Properties");
            Assert.Contains("/Properties", Page.Url);

        }


    }
}




