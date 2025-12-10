using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Threading.Tasks;

namespace store_pharmacyinch.Pages
{
    public class LoginModel : PageModel
    {
        public string ErrorMessage { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPost(string Username, string Password)
        {
<<<<<<< HEAD
            string conn = "Data Source=LEGION\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True;";
=======
            string conn = "Data Source=DESKTOP-PQ9PVQK\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True;";
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                string query = "SELECT * FROM Users WHERE Username=@Username AND PasswordHash=@Password";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Username", Username);
                    cmd.Parameters.AddWithValue("@Password", Password);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.Name, reader["Username"].ToString()),
                            new Claim("UserId", reader["Id"].ToString()),
                            new Claim(ClaimTypes.Role, (bool)reader["IsAdmin"] ? "Admin" : "User")
                        };

                        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

                        return RedirectToPage("/Index");
                    }
                    else
                    {
                        ErrorMessage = "Nom utilisateur ou mot de passe incorrect";
                        return Page();
                    }
                }
            }
        }
    }
}
