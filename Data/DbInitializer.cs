using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Dapper;

namespace JaffarisKlädsButik.Data
{
    public class DbInitializer
    {
        private readonly string _connString;

        public DbInitializer(string connectionString)
        {
            _connString = connectionString;
        }

        public void CreateTables()
        {
            using var conn = new SqlConnection(_connString);
            conn.Open();

            // skapar tabellerna om de inte redan finns, obs fick lite fel med databasen...!
            var sql = @"
                IF OBJECT_ID('Categories', 'U') IS NULL
                CREATE TABLE Categories (
                    CategoryId INT PRIMARY KEY IDENTITY(1,1),
                    Name NVARCHAR(100) NOT NULL
                );

                IF OBJECT_ID('Products', 'U') IS NULL
                CREATE TABLE Products (
                    ProductId INT PRIMARY KEY IDENTITY(1,1),
                    Name NVARCHAR(100) NOT NULL,
                    Description NVARCHAR(MAX),
                    Price DECIMAL(18,2) NOT NULL,
                    StockQuantity INT NOT NULL,
                    Supplier NVARCHAR(100),
                    CategoryId INT FOREIGN KEY REFERENCES Categories(CategoryId)
                );
                    IF OBJECT_ID('Customers', 'U') IS NULL
                    CREATE TABLE Customers (
                        CustomerId INT PRIMARY KEY IDENTITY(1,1),
                        FirstName NVARCHAR(50) NOT NULL,
                        LastName NVARCHAR(50) NOT NULL,
                        Email NVARCHAR(100) UNIQUE NOT NULL
                    );

                    IF OBJECT_ID('Orders', 'U') IS NULL
                    CREATE TABLE Orders (
                        OrderId INT PRIMARY KEY IDENTITY(1,1),
                        OrderDate DATETIME DEFAULT GETDATE(),
                        CustomerId INT FOREIGN KEY REFERENCES Customers(CustomerId)
                    );

                    IF OBJECT_ID('OrderItems', 'U') IS NULL
                    CREATE TABLE OrderItems (
                        OrderItemId INT PRIMARY KEY IDENTITY(1,1),
                        OrderId INT FOREIGN KEY REFERENCES Orders(OrderId),
                        ProductId INT FOREIGN KEY REFERENCES Products(ProductId),
                        Quantity INT NOT NULL,
                        PriceAtPurchase DECIMAL(18,2) NOT NULL
                    );";

            conn.Execute(sql);
        }
        public void SeedData()
        {
            using var conn = new SqlConnection(_connString);

            // Kolla kategorier
            var categoryCount = conn.ExecuteScalar<int>("SELECT COUNT(*) FROM Categories");
            if (categoryCount == 0)
            {
                var catSql = @"
            INSERT INTO Categories (Name) VALUES ('Tröjor');
            INSERT INTO Categories (Name) VALUES ('Byxor');
            INSERT INTO Categories (Name) VALUES ('Accessoarer');";
                conn.Execute(catSql);
            }

            // Skapar produkter till tabellerna
            var productCount = conn.ExecuteScalar<int>("SELECT COUNT(*) FROM Products");
            if (productCount == 0)
            {
                var prodSql = @"
                INSERT INTO Products (Name, Description, Price, StockQuantity, Supplier, CategoryId) VALUES 
                -- TRÖJOR (KategoriID 1)
                ('Vit T-shirt', 'Basic bomull', 199.00, 50, 'Gildan', 1),
                ('Stickad Tröja', 'Ullblandning', 899.00, 12, 'Peak', 1),
                ('Hoodie Grå', 'Mjuk insida', 599.00, 25, 'Nike', 1),
                ('Polotröja', 'Svart merino', 749.00, 10, 'Tiger', 1),
                ('Kortärmad Skjorta', 'Linne-mix', 449.00, 15, 'H&M', 1),

                -- BYXOR (KategoriID 2) - Notera att vi bara fortsätter med komma här
                ('Blå Jeans', 'Klassiska jeans', 599.00, 10, 'Levis', 2),
                ('Svarta Chinos', 'Slim fit', 499.00, 15, 'H&M', 2),
                ('Mjukisbyxor', 'Grå bomull', 299.00, 20, 'Nike', 2),
                ('Linnebyxor', 'Sommarbyxa', 699.00, 5, 'Zara', 2),
                ('Cargobyxor', 'Militärgröna', 799.00, 8, 'Dickies', 2),

                -- ACCESSOARER (KategoriID 3)
                ('Läderbälte', 'Brunt läder', 349.00, 10, 'Saddler', 3),
                ('Solglasögon', 'UV-skydd', 1299.00, 5, 'RayBan', 3),
                ('Keps', 'Klassisk baseboll', 249.00, 30, 'New Era', 3),
                ('Vinterhalsduk', 'Grå ull', 399.00, 12, 'Stayhard', 3),
                ('Klocka', 'Analog läderrem', 1499.00, 4, 'Casio', 3);";

                conn.Execute(prodSql);
            }
        }
    }
}