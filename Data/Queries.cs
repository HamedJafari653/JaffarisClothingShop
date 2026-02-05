using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using JaffarisKlädsButik.Models;
using Microsoft.Data.SqlClient;

namespace JaffarisKlädsButik.Data
{
    public class Queries
    {
        private string _connectionString = "Server=tcp:hamedsbutik.database.windows.net,1433;Initial Catalog=KlädButik;Persist Security Info=False;User ID=hamedsbutik;Password=XXXXX;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

        public IEnumerable<Product> GetProductsByCategory(int categoryId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "SELECT * FROM Products WHERE CategoryId = @Id";
                return connection.Query<Product>(sql, new { Id = categoryId });
            }
        }
    }
}