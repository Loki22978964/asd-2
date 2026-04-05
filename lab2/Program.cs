using System;
using lab2.Model;

namespace lab2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Введіть розмір хеш-таблиці: ");
            int size = int.Parse(Console.ReadLine() ?? "10");

            var table = new HashTable<double, Vector>(size);
            Random rnd = new Random();

            Console.WriteLine("\n--- Заповнення таблиці (Рівень 2: з колізіями) ---");
            for (int i = 0; i < size - 2; i++)
            {
                Vector v = new Vector(rnd.NextDouble() * 20 - 10, rnd.NextDouble() * 20 - 10);
                bool success = table.Add(v.Key, v, true);
                if (!success) Console.WriteLine("Не вдалося вставити елемент.");
            }

            table.PrintTable();

            Console.WriteLine("\n--- Видалення за критерієм (Довжина > 7) ---");
            table.RemoveByLength(7.0);

            Console.WriteLine("\nВміст після видалення:");
            table.PrintTable();

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}