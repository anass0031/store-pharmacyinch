using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using store_pharmacyinch.Data;

namespace store_pharmacyinch.Pages.Admin
{
    public class OrdersModel : PageModel
    {
        public List<OrderViewModel> Orders { get; set; } = new();
        private string conn = "Data Source=LEGION\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True;";

        public void OnGet()
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            Orders.Clear();
            using (var con = new SqlConnection(conn))
            {
                con.Open();
                string sql = @"
                    SELECT o.Id, o.UserId, o.ProductId, o.Quantity, o.Total, o.CreatedAt, o.Status,
                           u.Username, p.Name AS ProductName, p.Price
                    FROM Orders o
                    JOIN Users u ON o.UserId = u.Id
                    JOIN Products p ON o.ProductId = p.Id
                    ORDER BY o.CreatedAt DESC";
                using (var cmd = new SqlCommand(sql, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Orders.Add(new OrderViewModel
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

        public IActionResult OnPostUpdateStatus(int OrderId, string Status)
        {
            using (var con = new SqlConnection(conn))
            {
                con.Open();
                string sql = "UPDATE Orders SET Status=@status WHERE Id=@id";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@status", Status);
                    cmd.Parameters.AddWithValue("@id", OrderId);
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToPage();
        }
    }

    public class OrderViewModel : Order
    {
        public string Username { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
    }
}
