using System;
using System.Collections.Generic;


namespace Constructors_and_static_members
{
    internal class Task4
    {
        static void Main0()
        {
            List<Product> products = new List<Product>();
            products.Add(new Product("Хлеб", 50, 10));
            products.Add(new Product("Молоко", 80, 5));
            products.Add(new Product("Сыр", 200, 3));

            Console.WriteLine("Ассортимент магазина:");
            foreach (var product in products)
            {
                product.PrintInfo();
            }

            Console.WriteLine("\nПродажа товаров:");

            foreach (var product in products)
            {
                Console.Write($"\nСколько единиц товара \"{product.Name}\" продать? ");
                int count = Convert.ToInt32(Console.ReadLine());
                product.Sell(count);
                Console.WriteLine($"Текущая выручка магазина: {Product.GetTotalRevenue():F2} руб.");
            }

            Console.WriteLine($"\nИтог:");
            Console.WriteLine($"Общая выручка магазина: {Product.GetTotalRevenue():F2} руб.");
        }
    }
}

public class Product
{
    public string Name;
    public double Price;
    public int Quantity;

    private static double totalRevenue = 0;

    public Product(string name, double price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public void Sell(int soldCount)
    {
        if (soldCount <= Quantity)
        {
            double revenue = soldCount * Price;
            totalRevenue += revenue;
            Quantity -= soldCount;
            Console.WriteLine($"Продано {soldCount} шт. товара \"{Name}\" на сумму {revenue:F2} руб.");
        }
        else
        {
            Console.WriteLine($"Ошибка: недостаточно товара \"{Name}\"! В наличии только {Quantity} шт.");
        }
    }

    public static double GetTotalRevenue()
    {
        return totalRevenue;
    }

    public static void ResetRevenue()
    {
        totalRevenue = 0;
        Console.WriteLine("Выручка обнулена.");
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Товар: {Name}, Цена: {Price:F2} руб, В наличии: {Quantity} шт.");
    }
}
