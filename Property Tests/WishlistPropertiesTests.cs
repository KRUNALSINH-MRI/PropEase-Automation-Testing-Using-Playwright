using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Schema;
using Xunit;
using static System.Net.Mime.MediaTypeNames;

namespace PropEase.PlaywrightTests.Property_Tests
{
    public class WishlistPropertiesTests : IClassFixture<ClientPropertyPageFixture>
    {
        private readonly MessagePageFixture _clientPropertyPageFixture;
        private readonly IPage Page;

        public WishlistPropertiesTests(ClientPropertyPageFixture clientPropertyPageFixture)
        {
            Page = clientPropertyPageFixture.Page;
        }


        [Fact]
        public async Task Client_Should_Be_Able_To_View_All_Properties_List_In_The_Wishlist_Page()
        {
            await Page.ClickAsync("text=Wishlist");
            await Page.WaitForURLAsync("https://localhost:7298/Favorites/MyFavorites");


            // Page heading
            var heading = Page.Locator("h2", new() { HasText = "❤️ My Favorite Properties" });
            Assert.True(await heading.IsVisibleAsync());

            // Property cards
            var propertyCards = Page.Locator(".card");
            await propertyCards.First.WaitForAsync();

            int count = await propertyCards.CountAsync();
            Assert.True(count > 0, $"Expected properties, but found {count}");
        }





        [Fact]
        public async Task Property_Card_Should_Display_Basic_Details()
        {

            await Page.ClickAsync("text=Wishlist");
            await Page.WaitForURLAsync("https://localhost:7298/Favorites/MyFavorites");


            var firstCard = Page.Locator(".card").First;

            //Image
            Assert.True(await firstCard.Locator(".card-img-top").IsVisibleAsync());

            // Title
            Assert.True(await firstCard.Locator(".card-title").IsVisibleAsync());

            // Address / City
            Assert.True(await firstCard.Locator("p.text-muted").First.IsVisibleAsync());

            // Property Type
            Assert.True(await firstCard.GetByText("Type: Rent").IsVisibleAsync());

            //// Furnished Type
            Assert.True(await firstCard.GetByText("Furnish Type: ").IsVisibleAsync());

            // BHK Type
            Assert.True(await firstCard.GetByText("BHK: ").IsVisibleAsync());

            // Listed On
            Assert.True(await firstCard.GetByText("Listed on ").IsVisibleAsync());


            // Price
            Assert.True(await firstCard.GetByText("₹").IsVisibleAsync());

            // Area
            Assert.True(await firstCard.GetByText("sq.ft").IsVisibleAsync());

        }





        [Fact]
        public async Task Property_Card_Should_Display_Action_Buttons()
        {
            await Page.ClickAsync("text=Wishlist");
            await Page.WaitForURLAsync("https://localhost:7298/Favorites/MyFavorites");

            var firstCard = Page.Locator(".card").First;
            // Remove from Wishlist
            Assert.True(
                await firstCard.GetByRole(AriaRole.Button, new() { Name = "💔 Remove" }).IsVisibleAsync()
            );
            // Details
            Assert.True(
                await firstCard.GetByRole(AriaRole.Link, new() { Name = "View Details" }).IsVisibleAsync()
            );
        }





        [Fact]
        public async Task Client_Should_Be_Able_To_Open_Property_Details()
        {
            await Page.ClickAsync("text=Wishlist");
            await Page.WaitForURLAsync("https://localhost:7298/Favorites/MyFavorites");

            await Page.GetByRole(AriaRole.Link, new() { Name = "View Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            Assert.Contains("/Properties/Details/", Page.Url);
        }







        [Fact]
        public async Task Client_Should_Be_Able_To_Remove_Property_From_Wishlist()
        {
            await Page.ClickAsync("text=Wishlist");
            await Page.WaitForURLAsync("https://localhost:7298/Favorites/MyFavorites");

            await Page.GetByRole(AriaRole.Button, new() { Name = "💔 Remove" }).First.ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Favorites/MyFavorites");
            var heading = Page.Locator("p", new() { HasText = "You haven’t added any properties to your favorites yet.\r\n\r\n" });
            Assert.True(await heading.IsVisibleAsync());
        }






        [Fact]
        public async Task Empty_Wishlist_Page_Should_Have_Browse_Button_Working()
        {
            await Page.ClickAsync("text=Wishlist");
            await Page.WaitForURLAsync("https://localhost:7298/Favorites/MyFavorites");

            await Page.GetByRole(AriaRole.Link, new() { Name = "Browse Properties" }).First.ClickAsync();
            await Page.WaitForURLAsync("https://localhost:7298/Properties");
            Assert.Contains("/Properties", Page.Url);

        }





        [Fact]
        public async Task Property_Card_Should_Show_Image_Or_No_Image_Text()
        {
            await Page.ClickAsync("text=Wishlist");
            await Page.WaitForURLAsync("https://localhost:7298/Favorites/MyFavorites");

            var firstCard = Page.Locator(".card").First;
            bool hasImage = await firstCard.Locator("img.card-img-top").IsVisibleAsync();
            bool hasNoImageText = await firstCard.GetByText("Beautiful Family House").IsVisibleAsync();
            Assert.True(hasImage || hasNoImageText, "Property should show image or 'Beautiful Family House'");
        }





        [Fact]
        public async Task Client_Should_Be_Able_To_Go_Back_From_Property_Details()
        {
            await Page.ClickAsync("text=Wishlist");
            await Page.WaitForURLAsync("https://localhost:7298/Favorites/MyFavorites");
            await Page.GetByRole(AriaRole.Link, new() { Name = "View Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Back to List" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties");
            Assert.Contains("/Properties", Page.Url);

        }







        [Fact]
        public async Task Wishlist_Toggle_Add_Button_Should_Work()
        {
            await Page.GetByRole(AriaRole.Button, new() { Name = "❤️ Add" }).First.ClickAsync();
            await Page.ClickAsync("text=Wishlist");
            await Page.WaitForURLAsync("https://localhost:7298/Favorites/MyFavorites");
            var propertyCards = Page.Locator(".card");
            int count = await propertyCards.CountAsync();
            Assert.True(count == 1, $"Expected 1 property, but found {count}");

            await Page.ClickAsync("text=Properties");
            await Page.WaitForURLAsync("https://localhost:7298/Properties");
            await Page.GetByRole(AriaRole.Button, new() { Name = "❤️ Add" }).First.ClickAsync();
            await Page.ClickAsync("text=Wishlist");
            await Page.WaitForURLAsync("https://localhost:7298/Favorites/MyFavorites");
            var propertyCards2 = Page.Locator(".card");
            int count2 = await propertyCards2.CountAsync();
            Assert.True(count2 == 0, $"Expected 0 property, but found {count2}");

        }





        [Fact]
        public async Task Wishlist_Page_Should_Display_Correct_Heading_And_Text()
        {
            await Page.ClickAsync("text=Wishlist");
            await Page.WaitForURLAsync("https://localhost:7298/Favorites/MyFavorites");
            var heading = Page.Locator("h2", new() { HasText = "❤️ My Favorite Properties" });
            Assert.True(await heading.IsVisibleAsync());

            var infoText = Page.Locator("p", new() { HasText = "You haven’t added any properties to your favorites yet." });
            Assert.True(await infoText.IsVisibleAsync());

        }
    }
}




