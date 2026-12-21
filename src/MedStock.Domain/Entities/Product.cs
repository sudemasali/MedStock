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

        ValidatePrice(price);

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

    public void IncreaseStock(int quantity)
    {
        ValidateQuantity(quantity);

        StockQuantity = checked(StockQuantity + quantity);
    }

    public void DecreaseStock(int quantity)
    {
        ValidateQuantity(quantity);

        if (quantity > StockQuantity)
        {
            throw new InvalidOperationException(
                "Insufficient stock.");
        }

        StockQuantity -= quantity;
    }

    public void UpdatePrice(decimal price)
    {
        ValidatePrice(price);
        Price = price;
    }

    private static void ValidatePrice(decimal price)
    {
        if (price <= 0m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(price),
                price,
                "Price must be greater than 0.");
        }
    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                quantity,
                "Quantity must be positive.");
        }
    }
}


