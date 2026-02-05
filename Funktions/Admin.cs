using Dapper;
using JaffarisKlädsButik.Data;
using JaffarisKlädsButik.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class Admin
{
    private readonly string _connString = "Server=tcp:hamedsbutik.database.windows.net,1433;Initial Catalog=KlädButik;Persist Security Info=False;User ID=hamedsbutik;Password=XXXXX;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

    public List<Category> GetAllCategories()
    {
        using var conn = new SqlConnection(_connString);
        return conn.Query<Category>("SELECT * FROM Categories Name FROM Categories ").ToList();
    }
    public List<Product> GetAllProducts()
    {
        using var conn = new SqlConnection(_connString);
        return conn.Query<Product>("SELECT * FROM Products, Name, CategoryId From Products").ToList();
    }

    // LÄGG TILL KATEGORI
    public void AddCategory(string name)
    {
        using var conn = new SqlConnection(_connString);
        var sql = "INSERT INTO Categories (Name) VALUES (@Name)";
        conn.Execute(sql, new { Name = name });
    }

    // LÄGG TILL PRODUKT
    public void AddProduct(string name, string description, decimal price, int stock, string supplier, int categoryId)
    {
        using var conn = new SqlConnection(_connString);
        var sql = "INSERT INTO Products (Name, Description, Price, StockQuantity, Supplier, CategoryId) " +
                  "VALUES (@Name, @Description, @Price, @StockQuantity, @Supplier, @CategoryId)";

        // Matchade namn => exakt med SQL sträng
        conn.Execute(sql, new { Name = name, Description = description, Price = price, StockQuantity = stock, Supplier = supplier, CategoryId = categoryId });
    }

    // TA BORT PRODUKT
    public void DeleteProduct(int id)
    {
        using var conn = new SqlConnection(_connString);
        var sql = "DELETE FROM Products WHERE ProductId = @Id";
        conn.Execute(sql, new { Id = id });
    }
    public List<Category> GetCategoryMap()
    {
        using var conn = new SqlConnection(_connString);
        return conn.Query<Category>("SELECT CategoryId, Name FROM Categories").ToList();
    }
    public Admin(string connectionString)
    {
        _connString = connectionString;
    }
    public async Task ShowAllProducts()
    {
        using var conn = new SqlConnection(_connString);
        // Kopplar ihop Products med Categories för att se namnet på kategorin
        var sql = @"
        SELECT p.Name, p.Price, p.StockQuantity, c.Name as CategoryName 
        FROM Products p 
        JOIN Categories c ON p.CategoryId = c.CategoryId";

        var products = await conn.QueryAsync(sql);

        Console.WriteLine("\n--- LAGERLISTA ---");
        foreach (var p in products)
        {
            Console.WriteLine($"Produkt: {p.Name} | Pris: {p.Price} | Antal: {p.StockQuantity} | Kategori: {p.CategoryName}");
        }
    }

}