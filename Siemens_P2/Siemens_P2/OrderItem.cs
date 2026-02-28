namespace Siemens_P2;

public class OrderItem
{
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public OrderItem(string name, int qty, decimal price)
    {
        ProductName = name;
        Quantity = qty;
        UnitPrice = price;
    }
}