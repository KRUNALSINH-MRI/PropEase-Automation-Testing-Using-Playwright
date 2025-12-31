using Microsoft.Playwright;
using PropEase.PlaywrightTests.Fixtures;
using System.Threading.Tasks;
using System.Xml.Schema;
using Xunit;
using static System.Net.Mime.MediaTypeNames;

namespace PropEase.PlaywrightTests.Property_Tests
{
    public class EditPropertiesTests : IClassFixture<OwnerPropertyPageFixture>
    {
        private readonly MessagePageFixture _ownerPropertyPageFixture;
        private readonly IPage Page;

        public EditPropertiesTests(OwnerPropertyPageFixture ownerPropertyPageFixture)
        {
            Page = ownerPropertyPageFixture.Page;
        }




        [Fact]
        public async Task Back_Button_Should_Redirect_To_Correct_Page()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Edit/**");

            await Page.ClickAsync("text=Back to List");
            await Page.WaitForURLAsync("https://localhost:7298/Properties");
            Assert.Equal("https://localhost:7298/Properties", Page.Url);
        }




        [Fact]
        public async Task All_Fields_Should_Be_Mandatory()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Edit/**");

            await Page.FillAsync("input#Title", "");
            await Page.SelectOptionAsync("select#PropertyType", new[] { "-- Select Property Type --" });
            await Page.FillAsync("textarea#Description", "");
            await Page.FillAsync("input#Address", "");
            await Page.FillAsync("input#City", "");
            await Page.FillAsync("input#State", "");
            await Page.FillAsync("input#ZipCode", "");
            await Page.SelectOptionAsync("select#BHK", new[] { "-- Select BHK --" });
            await Page.FillAsync("input#Area", "");
            await Page.SelectOptionAsync("select#FurnishType", new[] { "-- Select Furnish Type --" });
            await Page.FillAsync("input#Price", "");
            await Page.SelectOptionAsync("select#Type", new[] { "Sale" });
            await Page.ClickAsync("text=Save Changes");
            // Check for validation messages
            Assert.True(await Page.IsVisibleAsync("text=The Title field is required."));
            Assert.True(await Page.IsVisibleAsync("text=The PropertyType field is required."));
            Assert.True(await Page.IsVisibleAsync("text=The Description field is required."));
            Assert.True(await Page.IsVisibleAsync("text=The Address field is required."));
            Assert.True(await Page.IsVisibleAsync("text=The City field is required."));
            Assert.True(await Page.IsVisibleAsync("text=The State field is required."));
            Assert.True(await Page.IsVisibleAsync("text=The ZipCode field is required."));
            Assert.True(await Page.IsVisibleAsync("text=The BHK field is required."));
            Assert.True(await Page.IsVisibleAsync("text=The Area field is required."));
            Assert.True(await Page.IsVisibleAsync("text=The Furnish Type field is required."));
            Assert.True(await Page.IsVisibleAsync("text=The Price field is required."));
        }





        [Fact]
        public async Task Image_Should_Be_Mandatory()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Edit/**");
            var filePath = Path.GetFullPath("");
            await Page.SetInputFilesAsync("input#ImageFile", filePath);
            //await Page.FillAsync("input#ImageUrl", filePath);


            await Page.ClickAsync("text=Save Changes");
        }





        [Fact]
        public async Task Edit_Property_With_Valid_Details_Should_Succeed()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Edit/**");

            await Page.FillAsync("input#Title", "Beautiful House");
            await Page.SelectOptionAsync("select#PropertyType", new[] { "Villa" });
            await Page.FillAsync("textarea#Description", "A beautiful family house.");
            await Page.FillAsync("input#Address", "6212 Main St");
            await Page.FillAsync("input#City", "Spring");
            await Page.FillAsync("input#State", "Bharuch");
            await Page.FillAsync("input#ZipCode", "621200");
            await Page.SelectOptionAsync("select#BHK", new[] { "5 BHK" });
            await Page.FillAsync("input#Area", "25000");
            await Page.SelectOptionAsync("select#FurnishType", new[] { "Semi Furnished" });
            await Page.FillAsync("input#Price", "550000");
            await Page.SelectOptionAsync("select#Type", new[] { "Rent" });
            // Upload an image
            var filePath = Path.GetFullPath("C:/Users/Krunal.Chhasatiya/Pictures/Designer.png");
            //await Page.SetInputFilesAsync("input#ImageURL", filePath);
            await Page.FillAsync("input#ImageUrl", filePath);
            await Page.ClickAsync("text=Save Changes");
            // Wait for navigation to properties list
            await Page.WaitForURLAsync("https://localhost:7298/Properties");
            // Verify that the new property appears in the list
            Assert.Contains("Beautiful House", await Page.ContentAsync());
        }





        [Fact]
        public async Task Edit_Page_Should_Have_Correct_Placeholders()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Edit/**");

            await Page.FillAsync("input#Title", "");
            await Page.SelectOptionAsync("select#PropertyType", new[] { "-- Select Property Type --" });
            await Page.FillAsync("textarea#Description", "");
            await Page.FillAsync("input#Address", "");
            await Page.FillAsync("input#City", "");
            await Page.FillAsync("input#State", "");
            await Page.FillAsync("input#ZipCode", "");
            await Page.SelectOptionAsync("select#BHK", new[] { "-- Select BHK --" });
            await Page.FillAsync("input#Area", "");
            await Page.SelectOptionAsync("select#FurnishType", new[] { "-- Select Furnish Type --" });
            await Page.FillAsync("input#Price", "");
            await Page.SelectOptionAsync("select#Type", new[] { "Sale" });
            await Page.ClickAsync("text=Save Changes");

            Assert.Equal("Enter property title", await Page.GetAttributeAsync("input#Title", "placeholder"));
            Assert.Equal(null, await Page.GetAttributeAsync("select#PropertyType", "placeholder"));
            Assert.Equal("Describe the property...", await Page.GetAttributeAsync("textarea#Description", "placeholder"));
            Assert.Equal("Enter address", await Page.GetAttributeAsync("input#Address", "placeholder"));
            Assert.Equal("City", await Page.GetAttributeAsync("input#City", "placeholder"));
            Assert.Equal("State", await Page.GetAttributeAsync("input#State", "placeholder"));
            Assert.Equal("Pincode", await Page.GetAttributeAsync("input#ZipCode", "placeholder"));
            Assert.Equal(null, await Page.GetAttributeAsync("select#BHK", "placeholder"));
            Assert.Equal("e.g. 1500 sq.ft", await Page.GetAttributeAsync("input#Area", "placeholder"));
            Assert.Equal(null, await Page.GetAttributeAsync("select#FurnishType", "placeholder"));
            Assert.Equal("e.g. 25000 or 5000000", await Page.GetAttributeAsync("input#Price", "placeholder"));
            Assert.Equal(null, await Page.GetAttributeAsync("select#Type", "placeholder"));
            Assert.Equal("Enter image URL", await Page.GetAttributeAsync("input#ImageUrl", "placeholder"));
        }





        [Fact]
        public async Task Edit_Page_Should_Have_Correct_Labels()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Edit/**");

            Assert.Equal("Title", await Page.Locator("label[for='Title']").InnerTextAsync());
            Assert.Equal("PropertyType", await Page.Locator("label[for='PropertyType']").InnerTextAsync());
            Assert.Equal("Description", await Page.Locator("label[for='Description']").InnerTextAsync());
            Assert.Equal("Address", await Page.Locator("label[for='Address']").InnerTextAsync());
            Assert.Equal("City", await Page.Locator("label[for='City']").InnerTextAsync());
            Assert.Equal("State", await Page.Locator("label[for='State']").InnerTextAsync());
            Assert.Equal("ZipCode", await Page.Locator("label[for='ZipCode']").InnerTextAsync());
            Assert.Equal("BHK", await Page.Locator("label[for='BHK']").InnerTextAsync());
            Assert.Equal("Area", await Page.Locator("label[for='Area']").InnerTextAsync());
            Assert.Equal("Furnish Type", await Page.Locator("label[for='FurnishType']").InnerTextAsync());
            Assert.Equal("Price", await Page.Locator("label[for='Price']").InnerTextAsync());
            Assert.Equal("Type", await Page.Locator("label[for='Type']").InnerTextAsync());
            Assert.Equal("Listed On", await Page.Locator("label[for='PostedOn']").InnerTextAsync());

        }





        [Fact]
        public async Task Edit_Page_Should_Have_Correct_Button_Texts()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Edit/**");

            Assert.Equal("Save Changes", await Page.GetByRole(AriaRole.Button, new() { Name = "Save Changes" }).GetAttributeAsync("value"));
            Assert.Equal("Back to List", await Page.GetByRole(AriaRole.Link, new() { Name = "Back to List" }).InnerTextAsync());
        }




        [Fact]
        public async Task Edit_Page_Should_Have_Correct_Dropdown_Options()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Edit/**");

            var propertyTypeOptions = await Page.Locator("select#PropertyType option").AllInnerTextsAsync();
            Assert.Contains("-- Select Property Type --", propertyTypeOptions);
            Assert.Contains("Independent House", propertyTypeOptions);
            Assert.Contains("Villa", propertyTypeOptions);
            Assert.Contains("Apartment", propertyTypeOptions);
            Assert.Contains("Duplex", propertyTypeOptions);
            Assert.Contains("Farm House", propertyTypeOptions);
            var bhkOptions = await Page.Locator("select#BHK option").AllInnerTextsAsync();
            Assert.Contains("-- Select BHK --", bhkOptions);
            Assert.Contains("1 RK", bhkOptions);
            Assert.Contains("1 BHK", bhkOptions);
            Assert.Contains("2 BHK", bhkOptions);
            Assert.Contains("3 BHK", bhkOptions);
            Assert.Contains("4 BHK", bhkOptions);
            Assert.Contains("5 BHK", bhkOptions);
            var furnishTypeOptions = await Page.Locator("select#FurnishType option").AllInnerTextsAsync();
            Assert.Contains("-- Select Furnish Type --", furnishTypeOptions);
            Assert.Contains("Fully Furnished", furnishTypeOptions);
            Assert.Contains("Semi Furnished", furnishTypeOptions);
            Assert.Contains("Unfurnished", furnishTypeOptions);
            var typeOptions = await Page.Locator("select#Type option").AllInnerTextsAsync();
            Assert.Contains("Rent", typeOptions);
            Assert.Contains("Sale", typeOptions);
        }



        [Fact]
        public async Task Edit_Page_Should_Have_Correct_Title()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Edit/**");

            var pageTitle = await Page.TitleAsync();
            Assert.Equal("Edit Property - PropEase", pageTitle);
        }





        [Fact]
        public async Task Edit_Page_Should_Have_Correct_Headings()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Edit/**");

            var heading1 = Page.Locator("h4", new()
            {
                HasText = "Basic Details"
            });
            string text1 = (await heading1.InnerTextAsync()).Trim();
            Assert.Contains("Basic Details", text1);

            var heading2 = Page.Locator("h4", new()
            {
                HasText = "Location Info"
            });
            string text2 = (await heading2.InnerTextAsync()).Trim();
            Assert.Contains("Location Info", text2);

            var heading3 = Page.Locator("h4", new()
            {
                HasText = "Property Specifications"
            });
            string text3 = (await heading3.InnerTextAsync()).Trim();
            Assert.Contains("Property Specifications", text3);

            var heading4 = Page.Locator("h4", new()
            {
                HasText = "Pricing"
            });
            string text4 = (await heading4.InnerTextAsync()).Trim();
            Assert.Contains("Pricing", text4);

            var heading5 = Page.Locator("h4", new()
            {
                HasText = "Media"
            });
            string text5 = (await heading5.InnerTextAsync()).Trim();
            Assert.Contains("Media", text5);

            var heading6 = Page.Locator("h4", new()
            {
                HasText = "Metadata"
            });
            string text6 = (await heading6.InnerTextAsync()).Trim();
            Assert.Contains("Metadata", text6);


        }





        [Fact]
        public async Task Price_Field_Should_Accept_Only_Numeric_Values()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Edit/**");

            await Page.FillAsync("input#Price", "InvalidPrice");
            // Try to submit the form
            await Page.ClickAsync("text=Save Changes");
            // Check for validation message
            Assert.True(await Page.IsVisibleAsync("text=The field Price must be a number."));

        }




        //[Fact]
        //public async Task Area_Field_Should_Accept_Only_Numeric_Values()
        //{
        //    await Page.ClickAsync("text=Add New Property");
        //    await Page.WaitForURLAsync("**/Properties/Create");
        //    await Page.FillAsync("input#Area", "InvalidArea");
        //    // Try to submit the form
        //    await Page.GetByRole(AriaRole.Button, new() { Name = "Post Property" }).ClickAsync();
        //    // Check for validation message
        //    Assert.True(await Page.IsVisibleAsync("text=The field Area must be a number."));
        //}





        [Fact]
        public async Task ZipCode_Field_Should_Accept_Only_Numeric_Values()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Edit/**");

            await Page.FillAsync("input#ZipCode", "InvalidZip");
            // Try to submit the form
            await Page.ClickAsync("text=Save Changes");
            // Check for validation message
            Assert.True(await Page.IsVisibleAsync("text=The field ZipCode must be a number."));
        }





        [Fact]
        public async Task Edit_Property_With_Existing_Title_Should_Show_Error()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "🧾 Details" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Details/**");
            await Page.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First.ClickAsync();
            await Page.WaitForURLAsync("**/Properties/Edit/**");

            await Page.FillAsync("input#Title", "Beautiful Family House");
            await Page.SelectOptionAsync("select#PropertyType", new[] { "Independent House" });
            await Page.FillAsync("textarea#Description", "A beautiful family house located in a serene environment.");
            await Page.FillAsync("input#Address", "123 Main St");
            await Page.FillAsync("input#City", "Springfield");
            await Page.FillAsync("input#State", "IL");
            await Page.FillAsync("input#ZipCode", "62704");
            await Page.SelectOptionAsync("select#BHK", new[] { "4 BHK" });
            await Page.FillAsync("input#Area", "2500");
            await Page.SelectOptionAsync("select#FurnishType", new[] { "Fully Furnished" });
            await Page.FillAsync("input#Price", "350000");
            await Page.SelectOptionAsync("select#Type", new[] { "Sale" });
            await Page.ClickAsync("text=Save Changes");
            // Check for error message
            Assert.True(await Page.IsVisibleAsync("text=A property with this title already exists."));
        }






    }
}




