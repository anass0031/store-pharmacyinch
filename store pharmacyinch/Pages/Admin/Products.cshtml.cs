using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using store_pharmacyinch.Data;
using System.Collections.Generic;
using System.Linq;

namespace store_pharmacyinch.Pages.Admin
{
    public class ProductsModel : PageModel
    {
        public List<Product> Products { get; set; } = new();
        public List<Category> Categories { get; set; } = new();

<<<<<<< HEAD
        private string conn = "Data Source=LEGION\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True;";
=======
        private string conn = "Data Source=DESKTOP-PQ9PVQK\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True;";
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19

        public void OnGet()
        {
            LoadCategories();
            LoadProducts();
        }

        private void LoadCategories()
        {
            Categories.Clear();
            using (var con = new SqlConnection(conn))
            {
                con.Open();
                string sql = "SELECT * FROM Categories";
                using (var cmd = new SqlCommand(sql, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Categories.Add(new Category
                        {
                            Id = (int)reader["Id"],
                            Name = reader["Name"].ToString()
                        });
                    }
                }
            }
        }

        private void LoadProducts()
        {
            Products.Clear();
            using (var con = new SqlConnection(conn))
            {
                con.Open();
                string sql = @"SELECT p.Id, p.Name, p.Description, p.Price, p.ImagePath, p.StockQuantity, p.CategoryId, c.Name AS CategoryName
                               FROM Products p
                               LEFT JOIN Categories c ON p.CategoryId = c.Id";
                using (var cmd = new SqlCommand(sql, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Products.Add(new Product
                        {
                            Id = (int)reader["Id"],
                            Name = reader["Name"].ToString(),
                            Description = reader["Description"].ToString(),
                            Price = (decimal)reader["Price"],
                            StockQuantity = reader["StockQuantity"] != DBNull.Value ? (int)reader["StockQuantity"] : 0,
                            ImagePath = reader["ImagePath"].ToString(),
                            CategoryId = reader["CategoryId"] != DBNull.Value ? (int)reader["CategoryId"] : 0,
                            CategoryName = reader["CategoryName"] != DBNull.Value ? reader["CategoryName"].ToString() : "Non d�fini"
                        });
                    }
                }
            }
        }

        // Ajouter un produit
        public IActionResult OnPostCreate(string Name, string Description, decimal Price, int CategoryId, int StockQuantity, string ImagePath)
        {
            using (var con = new SqlConnection(conn))
            {
                con.Open();
                string sql = @"INSERT INTO Products (Name, Description, Price, CategoryId, StockQuantity, ImagePath) 
                               VALUES (@n,@d,@p,@c,@s,@i)";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@n", Name);
                    cmd.Parameters.AddWithValue("@d", Description ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p", Price);
                    cmd.Parameters.AddWithValue("@c", CategoryId);
                    cmd.Parameters.AddWithValue("@s", StockQuantity);
                    cmd.Parameters.AddWithValue("@i", ImagePath ?? (object)DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }

            LoadCategories();
            LoadProducts();
            return Page();
        }

        // Supprimer un produit
        public IActionResult OnPostDelete(int Id)
        {
            using (var con = new SqlConnection(conn))
            {
                con.Open();
                string sql = "DELETE FROM Products WHERE Id=@id";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", Id);
                    cmd.ExecuteNonQuery();
                }
            }

            LoadCategories();
            LoadProducts();
            return Page();
        }

        // Modifier un produit
        public IActionResult OnPostUpdate(int Id, string Name, string Description, decimal Price, int CategoryId, int StockQuantity, string ImagePath)
        {
            using (var con = new SqlConnection(conn))
            {
                con.Open();
                string sql = @"UPDATE Products 
                               SET Name=@n, Description=@d, Price=@p, CategoryId=@c, StockQuantity=@s, ImagePath=@i
                               WHERE Id=@id";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@n", Name);
                    cmd.Parameters.AddWithValue("@d", Description ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p", Price);
                    cmd.Parameters.AddWithValue("@c", CategoryId);
                    cmd.Parameters.AddWithValue("@s", StockQuantity);
                    cmd.Parameters.AddWithValue("@i", ImagePath ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", Id);
                    cmd.ExecuteNonQuery();
                }
            }

            LoadCategories();
            LoadProducts();
            return Page();
        }
    }
}
