namespace MahaveerReliefAPI.Models
{
    public class DashboardStats
    {
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public int TotalProducts { get; set; }
        public int TotalCustomers { get; set; }
        public double RevenueChange { get; set; }
        public double OrdersChange { get; set; }
        public double ProductsChange { get; set; }
        public double CustomersChange { get; set; }
        public int ActiveProducts { get; set; }
        public int InactiveProducts { get; set; }
        public int LowStockProducts { get; set; }
        public int OutOfStockProducts { get; set; }
        public decimal AveragePrice { get; set; }
        public decimal TotalInventoryValue { get; set; }
    }

    public class CategoryStat
    {
        public string Category { get; set; } = string.Empty;
        public int Count { get; set; }
        public int ActiveCount { get; set; }
        public decimal TotalValue { get; set; }
    }

    public class RevenueByCategory
    {
        public string Category { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public double Percentage { get; set; }
    }

    public class SalesTrend
    {
        public string Date { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int Orders { get; set; }
        public int Customers { get; set; }
    }

    public class TopProduct
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal PotentialRevenue { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}