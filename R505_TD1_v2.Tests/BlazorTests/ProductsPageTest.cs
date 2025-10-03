using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace R505_TD1_v2.Tests.BlazorTests;
[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class ProductsPageTest : PageTest
{
    private const string _url = "http://localhost:5293/products";

    [Test]
    public async Task ProductsPage_Should_Load()
    {
        await Page.GotoAsync(_url);
        
        var h3Locator = Page.Locator("h3");
        await h3Locator.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        
        var h3Text = await h3Locator.InnerTextAsync();
        Assert.That(h3Text.Trim(), Is.EqualTo("Produits"));
    }
    [Test]
    public async Task AddProductButton_NavigatesToCreatePage()
    {
        await Page.GotoAsync(_url);
        
        await Page.Locator("#addProduct").ClickAsync();

        await Page.WaitForURLAsync("**/products/add");

        Assert.That(Page.Url, Does.EndWith("/products/add"));
    }
    
    [Test]
    public async Task ClickingProduct_NavigatesToProductDetail()
    {
        await Page.GotoAsync(_url);

        var firstProduct = Page.Locator(".list-group .list-group-item-action").First;
        await firstProduct.ClickAsync();

        await Page.WaitForURLAsync(new Regex(@"/ProductDetail/\d+$"));

        Assert.That(Page.Url, Does.Match(@".*/ProductDetail/\d+$"));
    }
}