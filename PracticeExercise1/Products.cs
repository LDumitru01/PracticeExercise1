namespace PracticeExercise1;

public class Products
{
    public int Id { get; set; }
    public string? Name { get; set; } = String.Empty;
    public double Price { get; set; }
    public int Quantity { get; set; }
    
    public override string ToString()
    {
        return $"ID: {Id} | Name: {Name} | Price: {Price} | Quantity: {Quantity}";
    }
    
}