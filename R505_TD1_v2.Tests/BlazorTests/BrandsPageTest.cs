using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace R505_TD1_v2.Tests.BlazorTests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class BrandsPageTest : PageTest
{
    private const string _url = "http://localhost:5293/brands";
    
    [Test]
    public async Task BrandsPage_Should_Load()
    {
        await Page.GotoAsync(_url);
        
        var h3Locator = Page.Locator("h3");
        await h3Locator.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        
        var h3Text = await h3Locator.InnerTextAsync();
        Assert.That(h3Text.Trim(), Is.EqualTo("Les Marques"));
    }
    
    [Test]
    public async Task ClickingBrand_NavigatesToBrandDetail()
    {
        await Page.GotoAsync(_url);

        var firstProduct = Page.Locator(".list-group .list-group-item-action").First;
        await firstProduct.ClickAsync();

        await Page.WaitForURLAsync(new Regex(@"/branddetail/\d+$"));

        Assert.That(Page.Url, Does.Match(@".*/branddetail/\d+$"));
    }
}