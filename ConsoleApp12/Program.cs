using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200 },
            new Product { Id = 2, Name = "Mouse", Category = "Electronics", Price = 30 },
            new Product { Id = 3, Name = "Chair", Category = "Furniture", Price = 150 },
            new Product { Id = 4, Name = "Table", Category = "Furniture", Price = 300 },
            new Product { Id = 5, Name = "Keyboard", Category = "Electronics", Price = 80 },
            new Product { Id = 6, Name = "Monitor", Category = "Electronics", Price = 400 }
        };

            var orders = new List<Order>
        {
            new Order { Id = 1, CustomerName = "Alex", ProductId = 1, Quantity = 1 },
            new Order { Id = 2, CustomerName = "Maria", ProductId = 2, Quantity = 3 },
            new Order { Id = 3, CustomerName = "Alex", ProductId = 3, Quantity = 2 },
            new Order { Id = 4, CustomerName = "John", ProductId = 4, Quantity = 1 },
            new Order { Id = 5, CustomerName = "Maria", ProductId = 5, Quantity = 2 },
            new Order { Id = 6, CustomerName = "John", ProductId = 2, Quantity = 5 },
            new Order { Id = 7, CustomerName = "Alex", ProductId = 5, Quantity = 1 }
        };

            Console.WriteLine("1.Товары дороже 100 (по убыванию цены):");

            var expensiveProducts = products
                .Where(p => p.Price > 100)
                .OrderByDescending(p => p.Price);

            foreach (var p in expensiveProducts)
            {
                Console.WriteLine($"{p.Name} — {p.Price}");
            }

            Console.WriteLine("\n2.Названия товаров в алфавитном порядке:");
            var productNames = products
                .OrderBy(p => p.Name)
                .Select(p => p.Name)
                .ToList();

            Console.WriteLine(" " + string.Join(", ", productNames));

            Console.WriteLine("\n3.Уникальные имена покупателей:");
            var uniqueCustomers = orders
                .Select(o => o.CustomerName)
                .Distinct();

            Console.WriteLine(" " + string.Join(", ", uniqueCustomers));

            Console.WriteLine("\n4.Статистика по категориям:");
            var categoryStats = products
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Count = g.Count(),
                    AveragePrice = g.Average(p => p.Price)
                });

            foreach (var stat in categoryStats)
            {
                Console.WriteLine($"{stat.Category}: кол-во = {stat.Count}, средняя цена = {stat.AveragePrice:F2}");
            }

            Console.WriteLine("\n5.Детализация заказов:");
            var orderDetails = orders.Join(
                products,
                order => order.ProductId,
                product => product.Id,
                (order, product) => new
                {
                    order.CustomerName,
                    ProductName = product.Name,
                    order.Quantity,
                    TotalCost = product.Price * order.Quantity
                });

            foreach (var item in orderDetails)
            {
                Console.WriteLine($"Покупатель: {item.CustomerName}   Товар: {item.ProductName}   Кол-во: {item.Quantity}   Стоимость: {item.TotalCost}");
            }
        }
    }
}
