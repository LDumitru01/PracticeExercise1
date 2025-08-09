namespace PracticeExercise1;

public class ProductService : IProducts
{
    public List<Product> Products = new List<Product>();
    public int NextId = 1;
    
    public void AddProduct()
    {
        Console.WriteLine("Adding product");
        Console.WriteLine("Enter product name:");
        string? name = Console.ReadLine();
        Console.WriteLine("Enter product price:");
        double price = double.Parse(Console.ReadLine() ?? "0" );
        Console.WriteLine("Enter product quantity:");
        int quantity = int.Parse(Console.ReadLine() ?? "0");

        Products.Add(new Product
        {
            Id = NextId++,
            Name = name,
            Price = price,
            Quantity = quantity 

        });

        SaveProductsToFile();

        Console.WriteLine("Product added and saved to file.");
    }
    
    public void LoadProductsFromFile()
    {
        var filePath = "Products.txt";
        if (File.Exists(filePath))
        {
            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length == 4)
                {
                    Products.Add(new Product
                    {
                        Id = int.Parse(parts[0]),
                        Name = parts[1],
                        Price = double.Parse(parts[2]),
                        Quantity = int.Parse(parts[3])
                    });
                }
            }
            
            if (Products.Count > 0)
                NextId = Products.Max(p => p.Id) + 1;
        }
    }
    
    private void SaveProductsToFile()
    {
        string filePath = "Products.txt";
        File.WriteAllLines(filePath, Products.Select(p => $"{p.Id},{p.Name},{p.Price},{p.Quantity}"));
    }

    public void RemoveProduct(int id)
    {
        Products.RemoveAll(p => p.Id == id);
        
        Console.WriteLine("Product removed");
        SaveProductsToFile();
    }

    public void FindProductByName(string? name)
    
    {
        Console.WriteLine("Product:");
        var product = Products.FirstOrDefault(p => p.Name != null && p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (product != null)
        {
            Console.WriteLine($"Product found: {product.Name} - {product.Price} Lei - Quantity: {product.Quantity}");
        }
        else
        {
            Console.WriteLine("Product not found.");
        }
    }

    public void UpdatePrice(int id, double newPrice)
    {
        var product = Products.Find(p => p.Id == id);
        if (product != null) product.Price = newPrice;
        
        SaveProductsToFile();
    }

    public void CalculateAllStockPrice()
    {
        double totalPrice = Products.Sum(p=>p.Price * p.Quantity);
        Console.WriteLine($"Total price: {totalPrice}");
    }

    public void ShowAllProducts()
    {
        Console.WriteLine("Product list:");
        Products.ForEach(p => Console.WriteLine(p));
    }
}