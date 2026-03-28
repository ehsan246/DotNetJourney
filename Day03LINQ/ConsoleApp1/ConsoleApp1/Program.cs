using System;
using System.Collections.Generic;
using System.Linq;

class Product
{
    public string Name { get; set; }
    public string Category { get; set; }
    public double Price { get; set; }
    public int Stock { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        List<Product> products = new List<Product>
        {
            new Product { Name = "Laptop",     Category = "Electronics", Price = 999.99, Stock = 5  },
            new Product { Name = "Phone",      Category = "Electronics", Price = 699.99, Stock = 12 },
            new Product { Name = "Desk",       Category = "Furniture",   Price = 299.99, Stock = 3  },
            new Product { Name = "Chair",      Category = "Furniture",   Price = 149.99, Stock = 8  },
            new Product { Name = "Headphones", Category = "Electronics", Price = 199.99, Stock = 20 },
            new Product { Name = "Lamp",       Category = "Furniture",   Price = 49.99,  Stock = 15 },
            new Product { Name = "Keyboard",   Category = "Electronics", Price = 79.99,  Stock = 30 },
            new Product { Name = "Monitor",    Category = "Electronics", Price = 399.99, Stock = 7  },
        };

        // 1. All electronics
        var electronics = products.Where(p => p.Category == "Electronics");
        Console.WriteLine("-- Electronics --");
        foreach (var p in electronics)
            Console.WriteLine($"  {p.Name} - ${p.Price}");

        // 2. Products under $200
        var affordable = products.Where(p => p.Price < 200);
        Console.WriteLine("\n-- Under $200 --");
        foreach (var p in affordable)
            Console.WriteLine($"  {p.Name} - ${p.Price}");

        // 3. Sorted by price
        var byPrice = products.OrderBy(p => p.Price);
        Console.WriteLine("\n-- By Price (asc) --");
        foreach (var p in byPrice)
            Console.WriteLine($"  {p.Name} - ${p.Price}");

        // 4. Names only
        var names = products.Select(p => p.Name);
        Console.WriteLine("\n-- Product Names --");
        foreach (var n in names)
            Console.WriteLine($"  {n}");

        // 5. Most expensive
        var mostExpensive = products.OrderByDescending(p => p.Price).FirstOrDefault();
        if (mostExpensive != null)
            Console.WriteLine($"\nMost Expensive: {mostExpensive.Name} - ${mostExpensive.Price}");

        // 6. Count electronics
        var electronicCount = products.Count(p => p.Category == "Electronics");
        Console.WriteLine($"\n-- Electronics Count -- \n  {electronicCount} products");

        // 7. Total value
        var totalValue = products.Sum(p => p.Price * p.Stock);
        Console.WriteLine($"\n-- Total Inventory Value -- \n  ${totalValue}");

        // 8. Group by category
        var grouped = products.GroupBy(p => p.Category);
        Console.WriteLine("\n-- Grouped by Category --");
        foreach (var group in grouped)
        {
            Console.WriteLine($"  {group.Key}:");
            foreach (var p in group)
                Console.WriteLine($"    {p.Name}");
        }

        // 9. Low stock
        var lowStock = products.Where(p => p.Stock < 6);
        Console.WriteLine("\n-- Low Stock --");
        foreach (var p in lowStock)
            Console.WriteLine($"  {p.Name} - {p.Stock} left");

        // 10. Average price
        var avgByCategory = products
            .GroupBy(p => p.Category)
            .Select(g => new { Category = g.Key, AvgPrice = g.Average(p => p.Price) });

        Console.WriteLine("\n-- Avg Price by Category --");
        foreach (var item in avgByCategory)
            Console.WriteLine($"  {item.Category}: ${Math.Round(item.AvgPrice, 2)}");
    }
}