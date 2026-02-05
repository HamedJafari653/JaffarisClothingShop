using Dapper;
using JaffarisKlädsButik.Data;
using JaffarisKlädsButik.Helpers;
using JaffarisKlädsButik.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace JaffarisKlädsButik.Funktions;

public class ShopFunktions
{
    private string _connString = "Server=tcp:hamedsbutik.database.windows.net,1433;Initial Catalog=KlädButik;Persist Security Info=False;User ID=hamedsbutik;Password=XXXXX;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

    // Hämta kategorier 
    public async Task<List<Category>> GetCategoriesAsync()
    {
        using var conn = new SqlConnection(_connString); // Använder samma sträng som Admin
        var sql = "SELECT * FROM Categories";
        var categories = await conn.QueryAsync<Category>(sql);
        return categories.ToList();
    }
    // Hämta produkter baserat på kategori
    public async Task<List<Product>> GetProductsByCategoryAsync(int categoryId)
    {
        using var conn = new SqlConnection(_connString);
        var sql = "SELECT * FROM Products WHERE CategoryId = @CatId";

        var products = await conn.QueryAsync<Product>(sql, new { CatId = categoryId });
        return products.ToList();
    }
    public ShopFunktions(string connectionString) 
    {
        _connString = connectionString;
    }

    public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
    {
        using var conn = new SqlConnection(_connString);

        var sql = @"
        SELECT * FROM Products 
        WHERE Name LIKE @search 
        OR Description LIKE @search 
        OR CategoryId = TRY_CAST(@exact AS INT)";

        return await conn.QueryAsync<Product>(sql, new
        {
            search = "%" + searchTerm + "%",
            exact = searchTerm
        });
    }
}
