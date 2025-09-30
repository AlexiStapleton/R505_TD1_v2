using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ClientBlazorAPI;
using ClientBlazorAPI.Models;
using ClientBlazorAPI.Services;
using ClientBlazorAPI.ViewModels;

var builder = WebAssemblyHostBuilder.CreateDefault(args);


builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
//builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("http://localhost:5104/api/")
});

// Enregistre ton service
// builder.Services.AddScoped<WebService<Product>>(sp =>
//     new WebService<Product>(sp.GetRequiredService<HttpClient>(), "product"));

builder.Services.AddScoped<WebService<Product>>(sp =>
    new WebService<Product>(sp.GetRequiredService<HttpClient>(), "product"));
builder.Services.AddScoped<WebService<Brand>>(sp =>
    new WebService<Brand>(sp.GetRequiredService<HttpClient>(), "brand"));
builder.Services.AddScoped<WebService<TypeProduct>>(sp =>
    new WebService<TypeProduct>(sp.GetRequiredService<HttpClient>(), "typeproduct"));

// ViewModels
builder.Services.AddScoped<ProductsViewModel>();
builder.Services.AddScoped<BrandsViewModel>();
builder.Services.AddScoped<TypeProductsViewModel>();

await builder.Build().RunAsync();