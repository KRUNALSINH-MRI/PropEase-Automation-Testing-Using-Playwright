using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Schema;
using Xunit;
using static System.Net.Mime.MediaTypeNames;

namespace PropEase.PlaywrightTests.Property_Tests
{
    public class SearchPropertiesTests : IClassFixture<ClientPropertyPageFixture>
    {
        private readonly MessagePageFixture _clientPropertyPageFixture;
        private readonly IPage Page;

        public SearchPropertiesTests(ClientPropertyPageFixture clientPropertyPageFixture)
        {
            Page = clientPropertyPageFixture.Page;
        }


        [Fact]
        public async Task Client_Should_Be_Able_To_View_All_Properties_List()
        {
            await Page.ClickAsync("text=PropEase");
            await Page.WaitForURLAsync("https://localhost:7298/");

            await Page.ClickAsync("text=Search");
            await Page.WaitForURLAsync("https://localhost:7298/Properties**");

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
            await Page.ClickAsync("text=PropEase");
            await Page.WaitForURLAsync("https://localhost:7298/");

            await Page.ClickAsync("text=Search");
            await Page.WaitForURLAsync("https://localhost:7298/Properties**");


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
            await Page.ClickAsync("text=PropEase");
            await Page.WaitForURLAsync("https://localhost:7298/");

            await Page.ClickAsync("text=Search");
            await Page.WaitForURLAsync("https://localhost:7298/Properties**");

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
        public async Task Client_Should_Be_Able_To_Open_Property_Details()
        {
            await Page.ClickAsync("text=PropEase");
            await Page.WaitForURLAsync("https://localhost:7298/");

            await Page.ClickAsync("text=Search");
            await Page.WaitForURLAsync("https://localhost:7298/Properties**");

            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            Assert.Contains("/Properties/Details/", Page.Url);
        }







        [Fact]
        public async Task Client_Should_Be_Able_To_Open_Contact_Owner_Page()
        {
            await Page.ClickAsync("text=PropEase");
            await Page.WaitForURLAsync("https://localhost:7298/");

            await Page.ClickAsync("text=Search");
            await Page.WaitForURLAsync("https://localhost:7298/Properties**");

            await Page.GetByRole(AriaRole.Link, new() { Name = "📩 Contact" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Messages/ContactOwner/**");
            Assert.Contains("/Messages/ContactOwner/", Page.Url);
        }






        [Fact]
        public async Task Wishlist_Button_Should_Toggle_Text()
        {
            await Page.ClickAsync("text=PropEase");
            await Page.WaitForURLAsync("https://localhost:7298/");

            await Page.ClickAsync("text=Search");
            await Page.WaitForURLAsync("https://localhost:7298/Properties**");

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
            await Page.ClickAsync("text=Logout");
            await Page.WaitForURLAsync("https://localhost:7298");
            await Page.ClickAsync("text=Login");
            await Page.WaitForURLAsync("https://localhost:7298/Identity/Account/Login");
            await Page.FillAsync("input#Input_Email", "owner@gmail.com");
            await Page.FillAsync("input#Input_Password", "Owner@123");
            await Page.ClickAsync("button#login-submit");
            await Page.WaitForURLAsync("https://localhost:7298/Properties");
            await Page.ClickAsync("text=PropEase");
            await Page.WaitForURLAsync("https://localhost:7298/");
            await Page.ClickAsync("text=Search");
            await Page.WaitForURLAsync("https://localhost:7298/Properties**");



            var firstCard = Page.Locator(".property-card").First;
            bool hasImage = await firstCard.Locator("img.card-img-top").IsVisibleAsync();
            bool hasNoImageText = await firstCard.GetByText("Property Image").IsVisibleAsync();
            Assert.True(hasImage || hasNoImageText, "Property should show image or 'Property Image'");
        }





        [Fact]
        public async Task Client_Should_Be_Able_To_Go_Back_From_Property_Details()
        {
            await Page.ClickAsync("text=PropEase");
            await Page.WaitForURLAsync("https://localhost:7298/");

            await Page.ClickAsync("text=Search");
            await Page.WaitForURLAsync("https://localhost:7298/Properties**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Back to List" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties");
            Assert.Contains("/Properties", Page.Url);

        }






        [Fact]
        public async Task Client_Should_Be_Able_To_See_List_Of_Properties_From_Particular_City()
        {
            await Page.ClickAsync("text=PropEase");
            await Page.WaitForURLAsync("https://localhost:7298/");
            await Page.SelectOptionAsync("select.city-select", new[] { "Springfield" });
            await Page.ClickAsync("text=Search");
            await Page.WaitForURLAsync("https://localhost:7298/Properties**");

            var firstCard = Page.Locator(".property-card").First;
            bool hasCity = await firstCard.GetByText("Springfield").IsVisibleAsync();
            // Address / City
            Assert.True(await firstCard.Locator("p.mb-2").First.IsVisibleAsync());
            Assert.True(hasCity, "First property card should belong to Springfield city");
        }





        [Fact]
        public async Task Client_Should_Be_Able_To_See_List_Of_Properties_Under_Specified_Price_Range()
        {
            await Page.ClickAsync("text=PropEase");
            await Page.WaitForURLAsync("https://localhost:7298/");

            await Page.FillAsync("#minPrice", "5000");
            await Page.FillAsync("#maxPrice", "20000");
            await Page.ClickAsync("text=Search");

            await Page.WaitForURLAsync("**/Properties**");

            var propertyCards = Page.Locator(".property-card");
            int count = await propertyCards.CountAsync();

            Assert.True(count > 0, $"Expected properties, but found {count}");

            for (int i = 0; i < count; i++)
            {
                var card = propertyCards.Nth(i);

                // Get only the line containing price
                string priceText = await card
                    .Locator("p.fw-semibold")
                    .InnerTextAsync();

                // Extract price using regex (₹5,000 → 5000)
                var match = Regex.Match(priceText, @"₹\s?([\d,]+)");

                Assert.True(match.Success, $"Price not found in text: {priceText}");

                int price = int.Parse(match.Groups[1].Value.Replace(",", ""));

                Assert.InRange(price, 5000, 20000);
            }
        }






        [Fact]
        public async Task Client_Should_Be_Able_To_See_The_List_Of_Properties_Above_MinPrice_Specified()
        {
            await Page.ClickAsync("text=PropEase");
            await Page.WaitForURLAsync("https://localhost:7298/");

            await Page.FillAsync("#minPrice", "5000");
            await Page.ClickAsync("text=Search");

            await Page.WaitForURLAsync("**/Properties**");

            var propertyCards = Page.Locator(".property-card");
            int count = await propertyCards.CountAsync();

            Assert.True(count > 0, $"Expected properties, but found {count}");

            for (int i = 0; i < count; i++)
            {
                var card = propertyCards.Nth(i);

                // Get only the line containing price
                string priceText = await card
                    .Locator("p.fw-semibold")
                    .InnerTextAsync();

                // Extract price using regex (₹5,000 → 5000)
                var match = Regex.Match(priceText, @"₹\s?([\d,]+)");

                Assert.True(match.Success, $"Price not found in text: {priceText}");

                int price = int.Parse(match.Groups[1].Value.Replace(",", ""));

                Assert.True(price >= 5000);
            }
        }





        [Fact]
        public async Task Client_Should_Be_Able_To_See_The_List_Of_Properties_Below_MaxPrice_Specified()
        {
            await Page.ClickAsync("text=PropEase");
            await Page.WaitForURLAsync("https://localhost:7298/");

            await Page.FillAsync("#maxPrice", "50000");
            await Page.ClickAsync("text=Search");

            await Page.WaitForURLAsync("**/Properties**");

            var propertyCards = Page.Locator(".property-card");
            int count = await propertyCards.CountAsync();

            Assert.True(count > 0, $"Expected properties, but found {count}");

            for (int i = 0; i < count; i++)
            {
                var card = propertyCards.Nth(i);

                // Get only the line containing price
                string priceText = await card
                    .Locator("p.fw-semibold")
                    .InnerTextAsync();

                // Extract price using regex (₹5,000 → 5000)
                var match = Regex.Match(priceText, @"₹\s?([\d,]+)");

                Assert.True(match.Success, $"Price not found in text: {priceText}");

                int price = int.Parse(match.Groups[1].Value.Replace(",", ""));

                Assert.True(price <= 50000);
            }
        }




        [Fact]
        public async Task Client_Should_See_Only_Rent_Properties_When_Type_Is_Rent()
        {
            // Navigate to home
            await Page.ClickAsync("text=PropEase");
            await Page.WaitForURLAsync("https://localhost:7298/");

            // Select Rent
            await Page.SelectOptionAsync("select.type-select", "Rent");

            // Search
            await Page.ClickAsync("text=Search");
            await Page.WaitForURLAsync("**/Properties**");

            var propertyCards = Page.Locator(".property-card");
            int count = await propertyCards.CountAsync();

            Assert.True(count > 0, "Expected Rent properties, but found none.");

            for (int i = 0; i < count; i++)
            {
                var card = propertyCards.Nth(i);

                // Locate type badge
                string typeText = await card
                    .Locator("span.badge.bg-primary")
                    .InnerTextAsync();

                Assert.Equal("Rent", typeText.Trim());
            }
        }







        [Fact]
        public async Task Client_Should_See_Only_Sale_Properties_When_Type_Is_Sale()
        {
            // Navigate to home
            await Page.ClickAsync("text=PropEase");
            await Page.WaitForURLAsync("https://localhost:7298/");

            // Select Sale
            await Page.SelectOptionAsync("select.type-select", "Sale");

            // Search
            await Page.ClickAsync("text=Search");
            await Page.WaitForURLAsync("**/Properties**");

            var propertyCards = Page.Locator(".property-card");
            int count = await propertyCards.CountAsync();

            Assert.True(count > 0, "Expected Sale properties, but found none.");

            for (int i = 0; i < count; i++)
            {
                var card = propertyCards.Nth(i);

                // Locate type badge
                string typeText = await card
                    .Locator("span.badge.bg-primary")
                    .InnerTextAsync();

                Assert.Equal("Sale", typeText.Trim());
            }
        }




        [Fact]
        public async Task Client_Should_Be_Able_To_Search_Properties_By_Title()
        {
            string searchKeyword = "PG"; // use a value that exists in DB

            await Page.ClickAsync("text=PropEase");
            await Page.WaitForURLAsync("https://localhost:7298/");

            // Enter title keyword
            await Page.FillAsync("input.search-input", searchKeyword);

            await Page.ClickAsync("text=Search");
            await Page.WaitForURLAsync("**/Properties**");

            var propertyCards = Page.Locator(".property-card");
            int count = await propertyCards.CountAsync();

            Assert.True(count > 0, $"No properties found for title '{searchKeyword}'");

            for (int i = 0; i < count; i++)
            {
                var card = propertyCards.Nth(i);

                string title = await card
                    .Locator("h5.card-title")
                    .InnerTextAsync();

                Assert.Contains(searchKeyword, title, StringComparison.OrdinalIgnoreCase);
            }
        }





        [Fact]
        public async Task Client_Should_Be_Able_To_Search_Properties_By_Address()
        {
            string searchKeyword = "Vadodara"; // city/address keyword

            await Page.ClickAsync("text=PropEase");
            await Page.WaitForURLAsync("https://localhost:7298/");

            await Page.FillAsync("input.search-input", searchKeyword);

            await Page.ClickAsync("text=Search");
            await Page.WaitForURLAsync("**/Properties**");

            var propertyCards = Page.Locator(".property-card");
            int count = await propertyCards.CountAsync();

            Assert.True(count > 0, $"No properties found for address '{searchKeyword}'");

            for (int i = 0; i < count; i++)
            {
                var card = propertyCards.Nth(i);

                string addressText = await card
                    .Locator("p.text-muted")
                    .First
                    .InnerTextAsync();

                Assert.Contains(searchKeyword, addressText, StringComparison.OrdinalIgnoreCase);
            }
        }




    }
}




