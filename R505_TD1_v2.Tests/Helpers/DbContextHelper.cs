using Microsoft.EntityFrameworkCore;
using R505_TD1_v2.Models.EntityFramework;

namespace R505_TD1_v2.Tests.Helpers;

public static class DbContextHelper
{
    public static ProductsdbContext GetInMemoryContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<ProductsdbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        
        var context = new ProductsdbContext(options);
        
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        return context;
    }
}