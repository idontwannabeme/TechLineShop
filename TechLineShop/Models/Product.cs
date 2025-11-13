using System.Collections.Generic;

namespace TechLineShop.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string Category { get; set; }
        public string Brand { get; set; }
    }

    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public System.DateTime OrderDate { get; set; }
        public string Status { get; set; } = "Обрабатывается";
        public decimal TotalAmount { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }

    public class OrderItem
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }

    public static class DataStore
    {
        public static List<Product> Products = new List<Product>
        {
            new Product { Id = 1, Name = "iPhone 14", Description = "Смартфон Apple", Price = 79990, StockQuantity = 10, Category = "Смартфоны", Brand = "Apple" },
            new Product { Id = 2, Name = "Samsung Galaxy S23", Description = "Смартфон Samsung", Price = 69990, StockQuantity = 8, Category = "Смартфоны", Brand = "Samsung" },
            new Product { Id = 3, Name = "MacBook Air", Description = "Ноутбук Apple", Price = 129990, StockQuantity = 5, Category = "Ноутбуки", Brand = "Apple" },
            new Product { Id = 4, Name = "Sony WH-1000XM4", Description = "Наушники", Price = 24990, StockQuantity = 15, Category = "Аксессуары", Brand = "Sony" }
        };

        public static List<Order> Orders = new List<Order>();
        public static List<OrderItem> Cart { get; set; } = new List<OrderItem>();
    }
}