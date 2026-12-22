namespace MedStock.Application.DTOs;

public class CreateProductDTO
{
    public String Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}