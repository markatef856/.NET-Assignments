using ConsoleApp1;

public class ProductService
{
   
    public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
    {
        List<Product> result = new List<Product>();

        foreach (Product product in products)
        {
            if (filter(product))
            {
                result.Add(product);
            }
        }

        return result;
    }
    public static void PrintProducts(string title, List<Product> products)
    {
        Console.WriteLine($"\n--- {title} ---");
        foreach (Product p in products)
        {
            Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");
        }
    }
    
    public static void PrintReport(List<Product> products, Action<Product> action)
    {
        foreach (Product p in products)
        {
            action(p);
        }
    }

    
    public static List<string> TransformProducts(List<Product> products, Func<Product, string> transformer)
    {
        List<string> result = new List<string>();
        foreach (Product p in products)
        {
            result.Add(transformer(p));
        }
        return result;
    }

    
    public static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
    {
        List<Product> result = new List<Product>();
        foreach (Product p in products)
        {
            if (condition(p))
            {
                result.Add(p);
            }
        }
        return result;
    }
}