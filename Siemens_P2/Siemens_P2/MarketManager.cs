using Siemens_P2;
public class MarketManager
{
    public List<Order> AllOrders { get; set; } = new();
    
    public string GetTopSpender()
    {
        if (AllOrders.Count == 0) return "No orders";

        Dictionary<string, decimal> customerSpending = new Dictionary<string, decimal>();

        foreach (var order in AllOrders)
        {
            if (!customerSpending.ContainsKey(order.CustomerName))
            {
                customerSpending[order.CustomerName] = 0;
            }
            customerSpending[order.CustomerName] += order.GetFinalPrice();
        }

        string topCustomer = "";
        decimal maxSpent = -1;

        foreach (var entry in customerSpending)
        {
            if (entry.Value > maxSpent)
            {
                maxSpent = entry.Value;
                topCustomer = entry.Key;
            }
        }

        return topCustomer;
    }

    // I considered popular products as the top 10% of products by quantity sold across all orders.
    public List<string> GetPopularProducts()
    {
        Dictionary<string, int> productCounts = new Dictionary<string, int>();

        foreach (var order in AllOrders)
        {
            foreach (var item in order.Items)
            {
                if (!productCounts.ContainsKey(item.ProductName))
                {
                    productCounts[item.ProductName] = 0;
                }
                productCounts[item.ProductName] += item.Quantity;
            }
        }

        var sortedList = new List<KeyValuePair<string, int>>(productCounts);
        sortedList.Sort((pair1, pair2) => pair2.Value.CompareTo(pair1.Value));
        int countToTake = (int)Math.Ceiling(sortedList.Count * 0.10);

        List<string> popularProducts = new List<string>();
        for (int i = 0; i < countToTake && i < sortedList.Count; i++)
        {
            popularProducts.Add($"{sortedList[i].Key} ({sortedList[i].Value} units)");
        }

        return popularProducts;
    }
}