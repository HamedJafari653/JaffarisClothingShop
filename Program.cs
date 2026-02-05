using JaffarisKlädsButik.Data;
using JaffarisKlädsButik.Funktions;
using JaffarisKlädsButik.Helpers;
using JaffarisKlädsButik.Helpers.JaffarisKlädsButik.Helpers;
using JaffarisKlädsButik.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Channels;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

class Program
{
    static async Task Main(string[] args)
    {
        string connectionString = "Server=tcp:hamedsbutik.database.windows.net,1433;Initial Catalog=KlädButik;Persist Security Info=False;User ID=hamedsbutik;Password=XXXXX3;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

        var initializer = new DbInitializer(connectionString);

        initializer.CreateTables(); // Bygger upp tabellerna i databasen
        initializer.SeedData();     // Fyll på
        var admin = new Admin(connectionString);
        var shopFunktions = new ShopFunktions(connectionString);
        var myCart = new Cart();

        bool isRunning = true;
        while (isRunning)
        {
            Console.Clear();
            Lowest.LowestPosition = 0;
            UIHelper.DrawCartWindow(myCart);
            DrawCartWindow(myCart);
            var logoRows = new List<string> { "# Välkommen till Jaffaris #", "Allt inom kläder" };
            Window logo = new Window("", 2, 1, logoRows);
            logo.Draw();

            var menuRows = new List<string> { "1. Startsida", "2. Shoppen", "3. Varukorgen", "4. Admin", "0. Avsluta" };
            Window kundMeny = new Window("Kundmeny", 50, 1, menuRows);
            kundMeny.Draw();
            DrawOffers();

            var statsRows = new List<string> { "28 st Keps med tryck", "23 st Gröna byxor", "19 st Ulltröjor" };
            Window stats = new Window("Bäst säljande produkter", 2, 16, statsRows);
            stats.Draw();

            // Vänta på val från användaren
            string choice = Menu.GetInput("\n\nVälj något och tryck Enter ");

            switch (choice)
            {
                case "1":
                    Console.WriteLine("Välkommen till Jaffaris Klädbutik!");
                    break;
                case "2":
                    await UIHelper.ShowShop(shopFunktions, myCart);
                    break;
                case "3":
                    await UIHelper.ShowCart(myCart);
                    break;
                case "4":
                    await ShowAdmin(admin, shopFunktions);
                    break;
                case "A":
                    UIHelper.QuickBuy(myCart, "Tröja", 149);
                    Menu.Wait();
                    break;
                case "B":
                    UIHelper.QuickBuy(myCart, "Byxor", 299);
                    Menu.Wait();
                    break;
                case "C":
                    UIHelper.QuickBuy(myCart, "Läderkskor", 450);
                    Menu.Wait();
                    break;
                case "0":
                    isRunning = false;
                    break;
            }
        }
    }
    static void DrawOffers()
    {
        var prod1 = new List<string> { "Tröja", "Fin tröja i ull", "Pris: 149 kr", "Tryck A för att köpa" };
        new Window("Erbjudande 1", 2, 7, prod1).Draw();

        var prod2 = new List<string> { "Byxor", "Levis Jeans", "Pris: 299 kr", "Tryck B för att köpa" };
        new Window("Erbjudande 2", 24, 7, prod2).Draw();

        var prod3 = new List<string> { "Läderkskor", "Moderna kängor", "Pris: 450 kr", "Tryck C för att köpa" };
        new Window("Erbjudande 3", 46, 7, prod3).Draw();
    }
    static void DrawCartWindow(Cart cart)
    {
        Console.Clear();
        Lowest.LowestPosition = 0;

        // 1. Skapa innehållet för varukorgs-fönstret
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

        Window cartWin = new Window("Varukorg", 80, 1, cartRows);
        cartWin.Draw();
    }
    static async Task ShowAdmin(Admin admin, ShopFunktions shopFunktions)
    {
        bool isAdminRunning = true;
        while (isAdminRunning)
        {
            Console.Clear();
            var adminRows = new List<string> 
            {
            "1. Lägg till produkt",
            "2. Visa alla produkter",
            "0. Gå tillbaka"
        };

            Window admWin = new Window("Admin", 2, 1, adminRows);
            admWin.Draw();

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    // Anropar helper!
                    await ProductHelper.AddItem(admin, shopFunktions);
                    break;
                case "2":
                    await admin.ShowAllProducts();
                    Console.WriteLine("\nKlicka på en tangent för att backa...");
                    Console.ReadKey();
                    break;
                case "0":
                    isAdminRunning = false; // Bryter loopen och går tillbaka till Main
                    break;
            }
        }
    }
}
