using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using store_pharmacyinch.Data;
namespace store_pharmacyinch.Pages.Products
{

    public class IndexModel : PageModel
    {
        public List<Product> Products { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public string Search { get; set; }
        public int? CategoryId { get; set; }

        public void OnGet(string search, int? categoryId)
        {
            Search = search;
            CategoryId = categoryId;

<<<<<<< HEAD
            string conn = "Data Source=LEGION\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True;";
=======
            string conn = "Data Source=DESKTOP-PQ9PVQK\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True;";
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();

                // Charger les cat�gories
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Categories", con))
                {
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

                // Charger les produits avec filtre
                string query = "SELECT * FROM Products WHERE 1=1";
                if (!string.IsNullOrEmpty(search)) query += " AND Name LIKE '%' + @search + '%'";
                if (categoryId.HasValue) query += " AND CategoryId=@catId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (!string.IsNullOrEmpty(search)) cmd.Parameters.AddWithValue("@search", search);
                    if (categoryId.HasValue) cmd.Parameters.AddWithValue("@catId", categoryId.Value);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Products.Add(new Product
                            {
                                Id = (int)reader["Id"],
                                Name = reader["Name"].ToString(),
                                Price = (decimal)reader["Price"],
                                ImagePath = reader["ImagePath"].ToString()
                            });
                        }
                    }
                }
            }
        }
    }

    
}
