using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using store_pharmacyinch.Data;

namespace store_pharmacyinch.Pages.Admin
{
    public class CategoriesModel : PageModel
    {
        public List<Category> Categories { get; set; } = new();
<<<<<<< HEAD
        private string conn = "Data Source=LEGION\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True;";
=======
        private string conn = "Data Source=DESKTOP-PQ9PVQK\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True;";
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19

        public void OnGet()
        {
            LoadCategories();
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

        public IActionResult OnPostCreate(string Name)
        {
            using (var con = new SqlConnection(conn))
            {
                con.Open();
                string sql = "INSERT INTO Categories (Name) VALUES (@n)";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@n", Name);
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToPage();
        }

        public IActionResult OnPostUpdate(int CategoryId, string Name)
        {
            using (var con = new SqlConnection(conn))
            {
                con.Open();
                string sql = "UPDATE Categories SET Name=@n WHERE Id=@id";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@n", Name);
                    cmd.Parameters.AddWithValue("@id", CategoryId);
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToPage();
        }

        public IActionResult OnPostDelete(int CategoryId)
        {
            using (var con = new SqlConnection(conn))
            {
                con.Open();
                string sql = "DELETE FROM Categories WHERE Id=@id";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", CategoryId);
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToPage();
        }
    }
}
