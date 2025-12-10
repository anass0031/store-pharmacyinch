using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using store_pharmacyinch.Data;

namespace store_pharmacyinch.Pages.Admin
{
    public class CartsModel : PageModel
    {
        public List<CartViewModel> Carts { get; set; } = new();
        private string conn = "Data Source=DESKTOP-PQ9PVQK\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True;";

        public void OnGet()
        {
            LoadCarts();
        }

        private void LoadCarts()
        {
            Carts.Clear();
            using (var con = new SqlConnection(conn))
            {
                con.Open();
                string sql = @"
                    SELECT o.Id, o.UserId, o.ProductId, o.Quantity, o.Total, o.CreatedAt, o.Status,
                           u.Username, p.Name AS ProductName, p.Price
                    FROM Carts o
                    JOIN Users u ON o.UserId = u.Id
                    JOIN Products p ON o.ProductId = p.Id
                    Cart BY o.CreatedAt DESC";
                using (var cmd = new SqlCommand(sql, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Carts.Add(new CartViewModel
                        {
                            Id = (int)reader["Id"],
                            UserId = (int)reader["UserId"],
                            ProductId = (int)reader["ProductId"],
                            Quantity = (int)reader["Quantity"],
                            Total = (decimal)reader["Total"],
                            CreatedAt = (DateTime)reader["CreatedAt"],
                            Status = reader["Status"].ToString(),
                            Username = reader["Username"].ToString(),
                            ProductName = reader["ProductName"].ToString(),
                            Price = (decimal)reader["Price"]
                        });
                    }
                }
            }
        }

        public IActionResult OnPostUpdateStatus(int CartId, string Status)
        {
            using (var con = new SqlConnection(conn))
            {
                con.Open();
                string sql = "UPDATE Carts SET Status=@status WHERE Id=@id";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@status", Status);
                    cmd.Parameters.AddWithValue("@id", CartId);
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToPage();
        }
    }

    public class CartViewModel : Cart
    {
        public string Username { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
    }
}
