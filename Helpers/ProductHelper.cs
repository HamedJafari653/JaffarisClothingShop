using JaffarisKlädsButik.Funktions;
using JaffarisKlädsButik.Helpers.JaffarisKlädsButik.Helpers;
using JaffarisKlädsButik.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JaffarisKlädsButik.Helpers
{
    public class ProductHelper
    {
        public static async Task AddItem(Admin admin, ShopFunktions shopFunktions)
        {
            Console.Clear();
            await DrawCategoryMap(shopFunktions);

            // Inmatning (Vi lägger till de fält som saknas)
            Console.SetCursorPosition(2, 2);
            string name = Menu.GetInput("Produktnamn");

            Console.SetCursorPosition(2, 4);
            string description = Menu.GetInput("Beskrivning"); 

            Console.SetCursorPosition(2, 6);
            decimal price = decimal.Parse(Menu.GetInput("Pris"));

            Console.SetCursorPosition(2, 8);
            int stock = int.Parse(Menu.GetInput("Antal i lager")); 

            Console.SetCursorPosition(2, 10);
            string supplier = Menu.GetInput("Leverantör"); 

            Console.SetCursorPosition(2, 12);
            int categoryId = int.Parse(Menu.GetInput("Kategori ID"));

            admin.AddProduct(name, description, price, stock, supplier, categoryId);

            Console.WriteLine("\nKlar! Produkten sparad.");
            Menu.Wait();
        }

        public static async Task DrawCategoryMap(ShopFunktions shopFunktions)
        {
            var categories = await shopFunktions.GetCategoriesAsync();
            var catLines = categories.Select(c => $"ID: {c.CategoryId} - {c.Name}").ToList();

            Window catWindow = new Window("Kategori-ID Lista", 45, 2, catLines);
            catWindow.Draw();
        }
    } 
} 
