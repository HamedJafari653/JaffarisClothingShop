using JaffarisKlädsButik.Data;
using JaffarisKlädsButik.Helpers;
using JaffarisKlädsButik.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace JaffarisKlädsButik.Funktions
{
    public class CustomerService
    {
        private readonly MyDbContext _db;
        private readonly Cart _cart;

        public CustomerService(MyDbContext db, Cart cart)
        {
            _db = db;
            _cart = cart;
        }

        public void ShowCart()
        {
            Console.Clear();
            Console.WriteLine("=== DIN VARUKORG ===");

            if (!_cart.Items.Any())
            {
                Console.WriteLine("Korgen är tom.");
                Console.ReadKey();
                return;
            }

            // Här ändrade vi från .Key/.Value till .Product/.Quantity
            foreach (var item in _cart.Items)
            {
                Console.WriteLine($"- {item.Product.Name}: {item.Quantity} st à {item.Product.Price} kr");
            }

            Console.WriteLine($"\nTOTALT: {_cart.GetTotal()} kr");
            Console.WriteLine("\n[K] Kassa | [T] Töm | [B] Tillbaka");

            var input = Console.ReadKey(true).Key;
            if (input == ConsoleKey.K) Checkout();
            if (input == ConsoleKey.T) _cart.Items.Clear();
        }

        private void Checkout()
        {
            Console.Clear();
            Console.WriteLine("=== KASSA ===");

            Console.Write("Ditt namn: ");
            string name = Console.ReadLine();
            Console.Write("Adress: ");
            string address = Console.ReadLine();

            Console.WriteLine("\nFrakt: 1. PostNord (39kr) | 2. DHL (69kr)");
            decimal shipping = Console.ReadLine() == "1" ? 39 : 69;

            decimal total = _cart.GetTotal() + shipping;

            Console.WriteLine("Bekräfta köp? (J/N)");
            if (Console.ReadKey(true).Key == ConsoleKey.J)
            {
                SaveOrder(name, address, total);
                Console.WriteLine("\nOrder sparad! Tack för ditt köp.");
                _cart.Items.Clear();
            }
            Console.ReadKey();
        }

        private void SaveOrder(string name, string address, decimal total)
        {
            var order = new Order
            {
                OrderDate = DateTime.Now,
                TotalAmount = total,
            };

            _db.Order.Add(order);
            _db.SaveChanges();
        }
    }
}
