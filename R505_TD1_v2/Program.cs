
using Microsoft.EntityFrameworkCore;
using R505_TD1_v2.Mapper;
using R505_TD1_v2.Models;
using R505_TD1_v2.Models.EntityFramework;
using R505_TD1_v2.Models.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ProductsdbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ProduitDb")));

// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor",
        policy =>
        {
            policy.WithOrigins("http://localhost:5293", "https://localhost:7269") // ton Blazor
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ProductsdbContext>();
builder.Services.AddScoped<IDataRepository<Product>, CRUDManager<Product>>();
builder.Services.AddScoped<IDataRepository<Brand>, CRUDManager<Brand>>();
builder.Services.AddScoped<IDataRepository<TypeProduct>, CRUDManager<TypeProduct>>();

builder.Services.AddScoped<TypeProductManager>();
builder.Services.AddScoped<BrandManager>();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.UseCors("AllowBlazor");
app.UseAuthorization();

app.MapControllers();

app.Run();