using ConsoleApp1;


List<Product> catalog = new List<Product>()
 {
     new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
     new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
     new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
     new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
     new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
     new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
     new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
     new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
     new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
     new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
 };


List<Product> electronics = ProductService.SearchProducts(catalog, p => p.Category == "Electronics");
ProductService.PrintProducts("Electronics", electronics);

List<Product> under50 = ProductService.SearchProducts(catalog, p => p.Price < 50);
ProductService.PrintProducts("Under $50", under50);

List<Product> inStock = ProductService.SearchProducts(catalog, p => p.Stock > 0);
ProductService.PrintProducts("In Stock", inStock);

List<Product> clothingUnder100 = ProductService.SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);
ProductService.PrintProducts("Clothing Under $100", clothingUnder100);

//================================================================================================================================

Console.WriteLine("\n--- Short Report ---");
ProductService.PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

Console.WriteLine("\n--- Detailed Report ---");
ProductService.PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));


Console.WriteLine("\n--- Summary List ---");
List<string> summaryList = ProductService.TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
foreach (string item in summaryList)
    Console.WriteLine(item);

Console.WriteLine("\n--- Price Labels ---");
List<string> priceLabels = ProductService.TransformProducts(catalog, p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");
foreach (string label in priceLabels)
    Console.WriteLine(label);


Console.WriteLine("\n--- Low-Stock Alert ---");
List<Product> lowStock = ProductService.FilterProducts(catalog, p => p.Stock < 20);
foreach (Product p in lowStock)
    Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");