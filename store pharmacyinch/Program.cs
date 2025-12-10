using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Data.SqlClient;

namespace store_pharmacyinch
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddRazorPages();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Login";
                    options.LogoutPath = "/Logout";
                    options.AccessDeniedPath = "/AccessDenied";
<<<<<<< HEAD
                 
=======
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19
                });

            builder.Services.AddAuthorization();

            var app = builder.Build();

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseSession();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapRazorPages();

            
            InitializeDatabase();

            app.Run();
        }

        private static void InitializeDatabase()
        {
<<<<<<< HEAD
            string conn = "Data Source=LEGION\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True;";
=======
            string conn = "Data Source=DESKTOP-PQ9PVQK\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True;";
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19
            using (var con = new SqlConnection(conn))
            {
                con.Open();

                string createUsers = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
                CREATE TABLE Users (
                Id INT PRIMARY KEY IDENTITY(1,1),
                Username NVARCHAR(100) UNIQUE NOT NULL,
                Email NVARCHAR(100) UNIQUE NOT NULL,
                PasswordHash NVARCHAR(MAX) NOT NULL,
                IsAdmin BIT DEFAULT 0
                )";
                Execute(con, createUsers);

                string createCategories = @"
                  IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Categories' AND xtype='U')
                  CREATE TABLE Categories (
                  Id INT PRIMARY KEY IDENTITY(1,1),
                  Name NVARCHAR(100) UNIQUE NOT NULL
                  )";
                Execute(con, createCategories);

                string createProducts = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Products' AND xtype='U')
                CREATE TABLE Products (
                Id INT PRIMARY KEY IDENTITY(1,1),
                Name NVARCHAR(200) NOT NULL,
                Description NVARCHAR(MAX),
                Price DECIMAL(10,2) NOT NULL,
                ImagePath NVARCHAR(500),
                StockQuantity INT NOT NULL DEFAULT 0,
                CategoryId INT FOREIGN KEY REFERENCES Categories(Id)
                )";
                Execute(con, createProducts);


<<<<<<< HEAD
                string createOrders = @"
=======
                string createCart = @"
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Orders' AND xtype='U')
                CREATE TABLE Orders (
                    Id INT PRIMARY KEY IDENTITY(1,1),
                    UserId INT FOREIGN KEY REFERENCES Users(Id),
                    ProductId INT FOREIGN KEY REFERENCES Products(Id),
                    Quantity INT NOT NULL,
                    Total DECIMAL(10,2) NOT NULL,
                    CreatedAt DATETIME DEFAULT GETDATE(),
                    Status NVARCHAR(50) DEFAULT 'Pending'
                )";
<<<<<<< HEAD
                Execute(con, createOrders);
=======
                Execute(con, createCart);
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19

                string insertCategories = @"
                IF NOT EXISTS (SELECT * FROM Categories)
                BEGIN
                    INSERT INTO Categories (Name) VALUES
                    ('digestion'),('angine'),('rhume'),('allergies'),('contraception'),
                    ('yeux'),('oreilles'),('peau'),('vitamines et compl�ments alimentaires'),
                    ('sommeil'),('hygi�ne'),('autres')
                END";
                Execute(con, insertCategories);

                string insertAdmin = @"
                IF NOT EXISTS (SELECT * FROM Users WHERE Username='admin')
                INSERT INTO Users (Username, Email, PasswordHash, IsAdmin)
                VALUES ('admin','admin@pharmacy.com','admin',1)";
                Execute(con, insertAdmin);
            }
        }

       
        private static void Execute(SqlConnection conn, string sql)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }
}
