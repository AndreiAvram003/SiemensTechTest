namespace Siemens_P2;

public class Order
{
    public string CustomerName { get; set; }
    public List<OrderItem> Items { get; set; } = new();

    public decimal GetFinalPrice()
    {
        decimal subtotal = Items.Sum(i => i.UnitPrice * i.Quantity);
        return subtotal > 500 ? subtotal * 0.9m : subtotal;
    }
}