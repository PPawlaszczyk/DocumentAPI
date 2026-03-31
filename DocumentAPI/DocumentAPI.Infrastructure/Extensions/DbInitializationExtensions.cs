using System.Reflection;
using System.Text.Json;
using DocumentAPI.Domain.Entities;
using DocumentAPI.Domain.Enums;
using DocumentAPI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DocumentAPI.Infrastructure.Extensions;

public static class DbInitializationExtensions
{
    private record SeedDocument(string DescriptiveNo, DocumentKind Kind, List<SeedItem> Items);
    private record SeedItem(string ArticleName, decimal TaxRate, decimal NetValue);

    public static async Task SeedInitialData(this DocumentDbContext context)
    {
        if (await context.Documents.AnyAsync()) return;

        var assemblyPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        var seedPath = Path.Combine(assemblyPath!, "Persistence", "SeedData", "documents.json");

        if (!File.Exists(seedPath)) return;

        var json = await File.ReadAllTextAsync(seedPath);
        var seedData = JsonSerializer.Deserialize<List<SeedDocument>>(json, new JsonSerializerOptions 
        { 
            PropertyNameCaseInsensitive = true 
        });

        if (seedData == null) return;

        foreach (var data in seedData)
        {
            var doc = new Document(data.DescriptiveNo, data.Kind);
            foreach (var item in data.Items)
            {
                doc.AddItem(item.ArticleName, item.TaxRate, item.NetValue);
            }
            
            context.Documents.Add(doc);
        }

        await context.SaveChangesAsync();
    }
}
