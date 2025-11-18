// See https://aka.ms/new-console-template for more information
using System.Diagnostics;
using _4LvlCatTSQLvsEF;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddInfraORMConnections(builder.Configuration);

var app = builder.Build();

// ... other app configurations

// Ensure database is created and migrations are applied, including seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<Ef_DbContext>();
    context.Database.Migrate(); 
}


Console.WriteLine($"TASK 1: Entity Framework (EF) VS TSQL SP");

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<Ef_DbContext>();

    Console.WriteLine("--- Fetching and Printing Category Data with Parent Names ---");

    var sw = Stopwatch.StartNew();

    var allCategories = context.Category.Include(c => c.ParentCategory).ToList();

    sw.Stop();

    Console.WriteLine($"Query Execution Time: {sw.ElapsedMilliseconds} ms");

    if (allCategories.Any())
    {
        foreach (var category in allCategories.OrderBy(c => c.ID))
        {
            string parentName = category.ParentCategory?.Title ?? "ROOT";
            string parentId = category.ParentID.HasValue ? category.ParentID.ToString() : "NULL";

            Console.WriteLine($"ID: {category.ID,-5} | Name: {category.Title,-25} | Parent ID: {parentId,-5} | Parent Name: {parentName}");
        }
    }
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<Ef_DbContext>();

    Console.WriteLine("--- Fetching and Printing Category Data using Stored Procedure ---");

    var sw = Stopwatch.StartNew();
    
    var categoriesWithParents = context.CategorySPDto
                                       .FromSqlRaw("EXEC sp_GetAllCategoriesWithParents")
                                       .ToList();

    sw.Stop();

    Console.WriteLine($"Query Execution Time: {sw.ElapsedMilliseconds} ms");


    if (categoriesWithParents.Any())
    {
        foreach (var category in categoriesWithParents)
        {
            string parentNameDisplay = category.parentTitle ?? "ROOT";
            string parentIdDisplay = category.parentID.HasValue ? category.parentID.ToString() : "NULL";

            Console.WriteLine($"ID: {category.id,-5} | Name: {category.title,-25} | Parent ID: {parentIdDisplay,-5} | Parent Name: {parentNameDisplay}");
        }
    }
}

Console.WriteLine($"TASK 2: memory allocation free base64");

var res = base64URLStringToGuidConverter.Base64UrlToGuid(base64URLStringToGuidConverter.GenerateBase64Url());

Console.WriteLine($"base64URLStringToGuidConverter: {res}");



app.Run();