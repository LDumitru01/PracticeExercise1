namespace PracticeExercise1;

public class ProductService : IProducts
{
    public List<Products> Products = new List<Products>();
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

        Products.Add(new Products
        {
            Id = NextId++,
            Name = name,
            Price = price,
            Quantity = quantity 

        });
        
        Console.WriteLine("Product added");
    }

    public void RemoveProduct(int id)
    {
        Products.RemoveAll(p => p.Id == id);
        
        Console.WriteLine("Product removed");
    }

    public void FindProductByName(string? name)
    
    {
        Console.WriteLine("Product:");
        var product = Products.FirstOrDefault(p => p.Name == name);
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