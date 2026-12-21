using MedStock.Domain.Entities;

namespace MedStock.UnitTests;

public class ProductTest
{
    [Fact]
    public void IncreaseStock_WhenQuantityIsPositive_ShouldIncreaseStock()
    {
        Product product = new Product("Bandaj", 100m, 20);

        product.IncreaseStock(5);

        Assert.Equal(25, product.StockQuantity);
    }


    [Fact]
    public void DecreaseStock_WhenStockIsSufficient_ShouldDecreaseStock()
    {
        Product product = new Product("Bandaj", 100m, 20);

        product.DecreaseStock(5);

        Assert.Equal(15, product.StockQuantity);
    }

    [Fact]
    public void DecreaseStock_WhenQuantityEqualsStock_ShouldReduceStockToZero()
    {
        Product product = new Product("Bandaj", 100m, 20);

        product.DecreaseStock(20);

        Assert.Equal(0, product.StockQuantity);
    }

    [Fact]  
    public void DecreaseStock_WhenQuantityExceedStock_ShouldThrowInvalidOperationException()
    {
        Product product = new Product("Bandaj", 100m, 20);

        Assert.Throws<InvalidOperationException>(
            () => product.DecreaseStock(25));

        Assert.Equal(20, product.StockQuantity);

    }

    [Theory]
    [InlineData(-5)]
    [InlineData(0)]  
    public void IncreaseStock_WhenQuantityInvalid_ShouldThrowArgumentOutOfRangeException(int quantity)
    {
        Product product = new Product("Bandaj", 100m, 20);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => product.IncreaseStock(quantity));
        Assert.Equal(20, product.StockQuantity);
    }

    [Theory]
    [InlineData(-5)]
    [InlineData(0)]  
    public void DecreaseStock_WhenQuantityInvalid_ShouldThrowArgumentOutOfRangeException(int quantity)
    {
        Product product = new Product("Bandaj", 100m, 20);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => product.DecreaseStock(quantity));
        Assert.Equal(20, product.StockQuantity);
    }

    [Fact]
    public void UpdatePrice_WhenPriceIsValid_ShouldUpdatePrice()
    {
        Product product = new Product("Bandaj", 100m, 20);

        product.UpdatePrice(150m);

        Assert.Equal(150m, product.Price);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void UpdatePrice_WhenPriceIsInvalid_ShouldThrowArgumentOutOfRangeException(decimal price)
    {
        Product product = new Product("Bandaj" ,100m, 20);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => product.UpdatePrice(price));
        
        Assert.Equal(100m, product.Price);
    }
    
    [Fact]
    public void Constructor_WhenValidParameters_ShouldCreateProduct()
    {
        Product product = new Product("Bandaj", 100m, 0);

        Assert.Equal("Bandaj", product.Name);
        Assert.Equal(100m, product.Price);
        Assert.Equal(0, product.StockQuantity);
        Assert.NotEqual(Guid.Empty, product.Id);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_WhenInvalidName_ShouldThrowArgumentException(string? name)
    {
        Assert.Throws<ArgumentException>(
            () => new Product(name!, 100m, 20));
    }

    [Theory]
    [InlineData(-10)]
    [InlineData(0)]
    
    public void Constructor_WhenInvalidPrice_ShouldThrowArgumentOutOfRangeException(decimal price)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Product("Bandaj", price, 20));
    }
    
    [Fact]
    public void Constructor_WhenNegativeStock_ShouldThrowArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Product("Bandaj", 100m, -5));
    }

    [Fact]
    public void IncreaseStock_WhenStockOverflows_ShouldThrowOverflowException()
    {
        Product product = new Product("Bandaj", 100m, int.MaxValue);
    
        Assert.Throws<OverflowException>(
            () => product.IncreaseStock(1));
        
        Assert.Equal(int.MaxValue,product.StockQuantity);
    }

}
