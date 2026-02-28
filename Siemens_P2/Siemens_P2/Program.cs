using Siemens_P2;

var manager = new MarketManager();


var order1 = new Order { CustomerName = "C1" };
order1.Items.Add(new OrderItem("MacBook Pro", 1, 2000m));
manager.AllOrders.Add(order1);

var order2 = new Order { CustomerName = "C2" };
order2.Items.Add(new OrderItem("Mouse", 2, 25m));
order2.Items.Add(new OrderItem("Keyboard", 1, 80m));
manager.AllOrders.Add(order2);


// Test Discount
Console.WriteLine($"Order 1 Final Price (After Discount): {order1.GetFinalPrice()}");
Console.WriteLine($"Order 2 Final Price (No Discount): {order2.GetFinalPrice()}");

// Test Top Spender
Console.WriteLine($"Top Spender: {manager.GetTopSpender()}");

// Test Popular Products
Console.WriteLine("\nProduct Popularity:");
var topItems = manager.GetPopularProducts();

foreach (var itemInfo in topItems)
{
    Console.WriteLine(itemInfo);
}