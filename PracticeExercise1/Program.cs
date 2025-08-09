using System.Diagnostics;

namespace PracticeExercise1;

public class Program
{
    static void Main()
    {
        var service = new ProductService();
        service.LoadProductsFromFile();

        bool running = true;
        
        
        while (running)
        {
            Console.WriteLine("MENU");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. ShowAllProducts");
            Console.WriteLine("3. Update Product");
            Console.WriteLine("4. Delete Product");
            Console.WriteLine("5. Find Product By Name");
            Console.WriteLine("6. Calculate All Stock Price");
            Console.WriteLine("7. Exit");
            
            
            string choice = (Console.ReadLine() ?? string.Empty);
            Console.Clear();
            
            switch(choice)
            {
                case "1":
                    service.AddProduct(); 
                    Console.ReadKey();
                    Console.Clear();
                    break;
                case "2":
                    service.ShowAllProducts();
                    Console.ReadKey();
                    Console.Clear();
                    break;
                case "3":
                    Console.WriteLine("Enter Product Id");
                    int id = int.Parse(Console.ReadLine() ?? string.Empty);
                    Console.WriteLine("Enter new Product Price");
                    double newPrice = double.Parse(Console.ReadLine() ?? string.Empty);
                    service.UpdatePrice(id, newPrice);
                    Console.ReadKey();
                    Console.Clear();
                    break;
                case "4" :
                    Console.WriteLine("Enter Product Id");
                    id = int.Parse(Console.ReadLine() ?? string.Empty);
                    service.RemoveProduct(id);
                    Console.ReadKey();
                    Console.Clear();
                    break;
                case "5":
                    Console.WriteLine("Enter Product Name: ");
                    string name = Console.ReadLine() ?? string.Empty;
                    service.FindProductByName(name);
                    Console.ReadKey();
                    Console.Clear();
                    
                    break;
                case "6":
                    service.CalculateAllStockPrice();
                    Console.ReadKey();
                    Console.Clear();
                    break;
                case "7":
                    Console.WriteLine("Iesire Din program");
                    return;
                case "0":
                    running = false; break;
            
                default:
                    Console.WriteLine("Invalid Choice!");
                    break;
            
            }
        }
        
       
        
    }
}