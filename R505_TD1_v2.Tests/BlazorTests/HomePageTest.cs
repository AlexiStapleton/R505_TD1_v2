using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace R505_TD1_v2.Tests.BlazorTests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class HomePageTest : PageTest
{
    private const string _url = "http://localhost:5293/";
    [Test]
    public async Task Clicking_Brands_NavigatesToBrands()
    {
        await Page.GotoAsync(_url);
        var brandsButton = Page.Locator("#brandsNav").First;
        await brandsButton.ClickAsync();
        
        await Page.WaitForURLAsync(new Regex(@"/brands"));
        Assert.That(Page.Url, Does.Match(@".*/brands"));
    }

    [Test]
    public async Task Clicking_ProductTypes_NavigatesToProductTypes()
    {
        await Page.GotoAsync(_url);
        var brandsButton = Page.Locator("#typeProductsNav").First;
        await brandsButton.ClickAsync();
        
        await Page.WaitForURLAsync(new Regex(@"/typeproducts"));
        Assert.That(Page.Url, Does.Match(@".*/typeproducts"));
    }
    [Test]
    public async Task Clicking_Home_NavigatesToHome()
    {
        await Page.GotoAsync(_url);
        var brandsButton = Page.Locator("#homeNav").First;
        await brandsButton.ClickAsync();
        
        await Page.WaitForURLAsync(new Regex(@"/"));
        Assert.That(Page.Url, Does.Match(@".*/"));
    }
    [Test]
    public async Task Clicking_Products_NavigatesToProducts()
    {
        await Page.GotoAsync(_url);
        var brandsButton = Page.Locator("#productsNav").First;
        await brandsButton.ClickAsync();
        
        await Page.WaitForURLAsync(new Regex(@"/products"));
        Assert.That(Page.Url, Does.Match(@".*/products"));
    }
}