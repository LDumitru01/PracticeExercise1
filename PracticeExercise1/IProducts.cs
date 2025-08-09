namespace PracticeExercise1;

public interface IProducts
{
    public void AddProduct();
    public void RemoveProduct(int id);
    public void FindProductByName(string? name);
    public void UpdatePrice(int id, double newPrice);
    public void CalculateAllStockPrice();
    public void ShowAllProducts();
}