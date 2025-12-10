using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Threading.Tasks;

namespace store_pharmacyinch.Pages
{
    public class RegisterModel : PageModel
    {
        public string ErrorMessage { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPost(string Username, string Email, string Password)
        {
<<<<<<< HEAD
            string conn = "Data Source=LEGION\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True;";
=======
            string conn = "Data Source=DESKTOP-PQ9PVQK\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True;";
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19

            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                try
                {
                    // Ajouter le nouvel utilisateur
                    string sql = "INSERT INTO Users (Username, Email, PasswordHash, IsAdmin) VALUES (@Username, @Email, @Password, 0)";
                    using (var cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Username", Username);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Password", Password);
                        cmd.ExecuteNonQuery();
                    }

                    // R�cup�rer l'ID du nouvel utilisateur
                    string sqlGetId = "SELECT Id FROM Users WHERE Username=@Username";
                    int newUserId;
                    using (var cmd = new SqlCommand(sqlGetId, con))
                    {
                        cmd.Parameters.AddWithValue("@Username", Username);
                        newUserId = (int)cmd.ExecuteScalar();
                    }

                    // Login automatique
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, Username),
                        new Claim("UserId", newUserId.ToString()),
                        new Claim(ClaimTypes.Role, "User")
                    };

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

                    return RedirectToPage("/Cart/Index");
                }
                catch (SqlException)
                {
                    ErrorMessage = "Nom utilisateur ou email d�j� utilis�.";
                    return Page();
                }
            }
        }
    }
}
