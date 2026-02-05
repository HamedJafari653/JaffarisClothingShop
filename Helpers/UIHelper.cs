using JaffarisKlädsButik.Funktions;
using JaffarisKlädsButik.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JaffarisKlädsButik.Helpers
{
    public static class UIHelper
    {
        public static void QuickBuy(Cart cart, string name, decimal price)
        {
            var produkt = new Product { Name = name, Price = price };
            cart.AddProduct(produkt);
        }

        public static async Task DrawCategoryMap(ShopFunktions shopFunktions)
        {
            var categories = await shopFunktions.GetCategoriesAsync();
            var catLines = categories.Select(c => $"ID: {c.CategoryId} - {c.Name}").ToList();

            Window catWindow = new Window("Tillgängliga Kategorier", 40, 2, catLines);
            catWindow.Draw();
        }
        public static void DrawCartWindow(Cart cart)
        {
            var cartRows = new List<string>();
            if (cart.TotalItems == 0)
            {
                cartRows.Add("Korgen är tom");
            }
            else
            {
                cartRows.Add($"{cart.TotalItems} st artiklar");
                cartRows.Add($"Totalt: {cart.GetTotal():C}");
            }

            new Window("Varukorg", 80, 1, cartRows).Draw();
        }
        public static async Task ShowShop(ShopFunktions shop, Cart cart)
        {
            bool inShop = true;
            while (inShop)
            {
                Console.Clear();
                // Rita alltid den lilla varukorgen uppe till höger
                DrawCartWindow(cart);

                // Hämta och rita kategorier
                var categories = await shop.GetCategoriesAsync();
                var catNames = categories.Select(c => $"{c.CategoryId}. {c.Name}").ToList();
                new Window("Kategorier", 2, 1, catNames).Draw();

                // Rita ett tomt fönster för produkter initialt
                new Window("Produkter", 25, 1, new List<string> { "Välj kategori..." }).Draw();

                // Användaren väljer kategori
                string input = Console.ReadLine(); // Läser direkt här för att undvika "Tryck på enter"-texten

                if (string.IsNullOrWhiteSpace(input) || input == "0")
                {
                    inShop = false;
                    continue;
                }

                // Hämta produkter baserat på valda ID:t
                var products = await shop.SearchProductsAsync(input);
                var prodList = products.Select(p => $"[{p.ProductId}] {p.Name} - {p.Price:C}").ToList();

                if (prodList.Count == 0) prodList.Add("Inga produkter hittades.");

                // Rensa och rita upp den uppdaterade vyn med produkterna
                Console.Clear();
                DrawCartWindow(cart);
                new Window("Kategorier", 2, 1, catNames).Draw();
                new Window("Produkter", 25, 1, prodList).Draw();

                // Möjlighet att köpa en produkt direkt
                Console.WriteLine("\nSkriv Produkt-ID för att köpa, eller 'R' för att gå tillbaka till kategorier:");
                string shopAction = Console.ReadLine()?.ToUpper();

                if (shopAction != "R" && int.TryParse(shopAction, out int pId))
                {
                    var selectedProduct = products.FirstOrDefault(p => p.ProductId == pId);
                    if (selectedProduct != null)
                    {
                        cart.AddProduct(selectedProduct);
                    }
                }
            }
        }
        public static async Task ShowCart(Cart cart)
        {
            bool inCart = true;
            string shippingMethod = "Inget valt";
            decimal shippingCost = 0;

            while (inCart)
            {
                Console.Clear();
                DrawCartWindow(cart);
                Lowest.LowestPosition = 0;

                var cartRows = cart.Items.Select(i => $"{i.Quantity} st {i.Product.Name} - {i.Product.Price * i.Quantity:C}").ToList();

                if (cart.TotalItems == 0) cartRows.Add("Korgen är tom");

                Console.WriteLine($"\n Vald frakt: {shippingMethod} ({shippingCost:C})");
                Console.WriteLine($" Summa varor: {cart.GetTotal():C}");
                Console.WriteLine($" TOTALT ATT BETALA: {cart.GetTotal() + shippingCost:C}");

                Console.WriteLine("\n --- FRAKTVAL ---");
                Console.WriteLine(" 1. Standardfrakt (Postnord) - 49 kr");
                Console.WriteLine(" 2. Expressfrakt (Budbee) - 99 kr");
                Console.WriteLine("\n X Checka ut och betala");
                Console.WriteLine(" 0 Gå tillbaka");

                string input = Console.ReadLine()?.ToUpper() ?? "";

                if (input == "1") { shippingMethod = "Postnord"; shippingCost = 49; }
                else if (input == "2") { shippingMethod = "Budbee"; shippingCost = 99; }
                else if (input == "X")
                {
                    if (cart.TotalItems > 0 && shippingCost > 0)
                    {
                        Console.WriteLine("\n Betalning godkänd! Varukorgen töms...");
                        cart.Clear();
                        Console.ReadKey();
                        inCart = false;
                    }
                    else
                    {
                        Console.WriteLine("\n Fel: Lägg till varor och välj frakt först!");
                        Console.ReadKey();
                    }
                }
                else if (input == "0") { inCart = false; }
            }
        }
    }
}
