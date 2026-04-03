using System;


namespace Constructors_and_static_members
{
    internal class Task3
    {
        static void Main0()
        {
            CurrencyConverter.SetRates(90, 98);


            Console.Write("\nВведите количество долларов для обмена: ");
            double usdAmount = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введите количество евро для обмена: ");
            double euroAmount = Convert.ToDouble(Console.ReadLine());

            double rubFromUsd = CurrencyConverter.ConvertUsdToRub(usdAmount);
            double rubFromEuro = CurrencyConverter.ConvertEuroToRub(euroAmount);

            Console.WriteLine($"\nРезультат конвертации:");
            Console.WriteLine($"{usdAmount} USD = {rubFromUsd:F2} RUB");
            Console.WriteLine($"{euroAmount} EUR = {rubFromEuro:F2} RUB");
            Console.WriteLine($"Итого: {(rubFromUsd + rubFromEuro):F2} RUB");
        }
    }
    public class CurrencyConverter
    {
        private static double UsdToRubRate;
        private static double EuroToRubRate;

        public static void SetRates(double usdRate, double euroRate)
        {
            UsdToRubRate = usdRate;
            EuroToRubRate = euroRate;
            Console.WriteLine($"Курсы установлены: 1 USD = {UsdToRubRate} RUB, 1 EUR = {EuroToRubRate} RUB");
        }

        public static double ConvertUsdToRub(double usd)
        {
            return usd * UsdToRubRate;
        }

        public static double ConvertEuroToRub(double euro)
        {
            return euro * EuroToRubRate;
        }
    }
}