using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using store_pharmacyinch.Data;
using System.Security.Claims;
using System.Collections.Generic;

namespace store_pharmacyinch.Pages.Products
{
    public class DetailsModel : PageModel
    {
<<<<<<< HEAD
        private string conn = "Data Source=LEGION\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True;";
=======
        private string conn = "Data Source=DESKTOP-PQ9PVQK\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True;";
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19

        [BindProperty]
        public Product Product { get; set; }

        public void OnGet(int id)
        {
            using (var con = new SqlConnection(conn))
            {
                con.Open();
                var cmd = new SqlCommand("SELECT * FROM Products WHERE Id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Product = new Product
                        {
                            Id = (int)reader["Id"],
                            Name = reader["Name"].ToString(),
                            Description = reader["Description"].ToString(),
                            Price = (decimal)reader["Price"],
                            ImagePath = reader["ImagePath"].ToString(),
                            StockQuantity = reader["StockQuantity"] != DBNull.Value ? (int)reader["StockQuantity"] : 0,
                            CategoryId = reader["CategoryId"] != DBNull.Value ? (int)reader["CategoryId"] : 0
                        };
                    }
                    else
                    {
                        RedirectToPage("/Products/Index");
                    }
                }
            }
        }

        public IActionResult OnPostAddToCart(int ProductId, int Quantity)
        {
            int userId = 0;
            if (User.Identity.IsAuthenticated)
            {
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "UserId");
                if (userIdClaim != null)
                    int.TryParse(userIdClaim.Value, out userId);
            }

            if (userId == 0)
                return RedirectToPage("/Login");

            using (var con = new SqlConnection(conn))
            {
                con.Open();

                var cmdStock = new SqlCommand("SELECT StockQuantity, Price FROM Products WHERE Id=@id", con);
                cmdStock.Parameters.AddWithValue("@id", ProductId);
                using (var reader = cmdStock.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int stock = (int)reader["StockQuantity"];
                        decimal price = (decimal)reader["Price"];
                        if (Quantity > stock)
                        {
                            TempData["Error"] = "Quantit� demand�e sup�rieure au stock disponible.";
                            return RedirectToPage(new { id = ProductId });
                        }

                        reader.Close();

                        // Ajouter dans Orders
                        var cmdInsert = new SqlCommand(
                            "INSERT INTO Orders (UserId, ProductId, Quantity, Total, CreatedAt, Status) " +
                            "VALUES (@userId, @prodId, @qty, @total, GETDATE(), 'En cours')", con);
                        cmdInsert.Parameters.AddWithValue("@userId", userId);
                        cmdInsert.Parameters.AddWithValue("@prodId", ProductId);
                        cmdInsert.Parameters.AddWithValue("@qty", Quantity);
                        cmdInsert.Parameters.AddWithValue("@total", price * Quantity);
                        cmdInsert.ExecuteNonQuery();

<<<<<<< HEAD
                        // Diminuer stock 
                        /*
=======
                       /* // Diminuer stock
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19
                        var cmdUpdateStock = new SqlCommand(
                            "UPDATE Products SET StockQuantity = StockQuantity - @qty WHERE Id=@id", con);
                        cmdUpdateStock.Parameters.AddWithValue("@qty", Quantity);
                        cmdUpdateStock.Parameters.AddWithValue("@id", ProductId);
                        cmdUpdateStock.ExecuteNonQuery();*/
                    }
                }
            }

            return RedirectToPage("/Cart/Index");
        }
    }
}
