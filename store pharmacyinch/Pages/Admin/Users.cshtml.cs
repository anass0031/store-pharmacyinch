using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using store_pharmacyinch.Data;
namespace store_pharmacyinch.Pages.Admin
{
    public class UsersModel : PageModel
    {
        public List<User> Users { get; set; } = new();
<<<<<<< HEAD
        private string conn = "Data Source=LEGION\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True;";
=======
        private string conn = "Data Source=DESKTOP-PQ9PVQK\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True;";
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19

        public void OnGet()
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            Users.Clear();
            using (var con = new SqlConnection(conn))
            {
                con.Open();
                string sql = "SELECT * FROM Users";
                using (var cmd = new SqlCommand(sql, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Users.Add(new User
                        {
                            Id = (int)reader["Id"],
                            Username = reader["Username"].ToString(),
                            Email = reader["Email"].ToString(),
                            IsAdmin = (bool)reader["IsAdmin"]
                        });
                    }
                }
            }
        }

        public IActionResult OnPostDelete(int UserId)
        {
            using (var con = new SqlConnection(conn))
            {
                con.Open();
                string sql = "DELETE FROM Users WHERE Id=@id";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", UserId);
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToPage();
        }
    }
}