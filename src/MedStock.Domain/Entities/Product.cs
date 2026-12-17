namespace MedStock.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }

    public Product(string name, decimal price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Name cannot be empty.",
                nameof(name));
        }
    
        if (price <= 0m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(price),
                price,
                "Price must be greater than 0.");
        }

        if (stockQuantity < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(stockQuantity),
                stockQuantity,
                "Stock quantity cannot be negative.");
        }



        Id = Guid.NewGuid();
        Name = name;
        Price = price;
        StockQuantity = stockQuantity;
    }
}


